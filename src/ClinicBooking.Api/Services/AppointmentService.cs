using System.Linq.Expressions;
using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Data;
using ClinicBooking.Api.Dtos.Appointments;
using ClinicBooking.Api.Exceptions;
using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Services;

/// <summary>
/// Owns the two rules the project is really about: a slot can only be booked once, and cancelling frees it again.
/// The service checks them so the caller gets a clean 409, and the database enforces them so two simultaneous
/// requests cannot both pass the check.
/// </summary>
public sealed class AppointmentService : IAppointmentService
{
    private static readonly Expression<Func<Appointment, AppointmentDto>> ToDto = appointment => new AppointmentDto
    {
        Id = appointment.Id,
        DoctorId = appointment.DoctorId,
        DoctorName = appointment.Doctor.FullName,
        Specialty = appointment.Doctor.Specialty,
        PatientId = appointment.PatientId,
        PatientName = appointment.Patient.FullName,
        StartsAt = appointment.StartsAt,
        EndsAt = appointment.EndsAt,
        Status = appointment.Status,
        CreatedAtUtc = appointment.CreatedAtUtc,
        CancelledAtUtc = appointment.CancelledAtUtc,
        CancellationReason = appointment.CancellationReason,
        Notes = appointment.Notes
    };

    private readonly ClinicDbContext _db;
    private readonly ISlotCalculator _slotCalculator;
    private readonly TimeProvider _timeProvider;

    public AppointmentService(ClinicDbContext db, ISlotCalculator slotCalculator, TimeProvider timeProvider)
    {
        _db = db;
        _slotCalculator = slotCalculator;
        _timeProvider = timeProvider;
    }

    public async Task<AppointmentDto> BookAsync(BookAppointmentRequest request, CurrentUser currentUser, CancellationToken cancellationToken)
    {
        var doctor = await _db.Doctors
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken)
            ?? throw new NotFoundException("Doctor", request.DoctorId);

        if (!doctor.IsActive)
        {
            throw new BusinessRuleException($"{doctor.FullName} is not accepting bookings.");
        }

        var patientId = ResolvePatientId(request.PatientId, currentUser);
        var patientExists = await _db.Patients.AnyAsync(p => p.Id == patientId, cancellationToken);
        if (!patientExists)
        {
            throw new NotFoundException("Patient", patientId);
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var startsAt = NormalizeToUtc(request.StartsAt);

        if (startsAt <= now)
        {
            throw new BusinessRuleException("An appointment cannot be booked in the past.");
        }

        var date = DateOnly.FromDateTime(startsAt);
        var slotsForDate = _slotCalculator.BuildSlotsForDate(doctor, doctor.Schedules, date);

        if (!slotsForDate.Contains(startsAt))
        {
            throw new BusinessRuleException(DescribeUnbookableSlot(doctor, date, startsAt, slotsForDate));
        }

        var alreadyTaken = await _db.Appointments.AnyAsync(
            a => a.DoctorId == doctor.Id && a.StartsAt == startsAt && a.Status != AppointmentStatus.Cancelled,
            cancellationToken);

        if (alreadyTaken)
        {
            throw new ConflictException($"The slot on {startsAt:yyyy-MM-dd HH:mm} is already booked.");
        }

        var appointment = new Appointment
        {
            DoctorId = doctor.Id,
            PatientId = patientId,
            StartsAt = startsAt,
            EndsAt = startsAt.AddMinutes(doctor.SlotDurationMinutes),
            Status = AppointmentStatus.Booked,
            CreatedAtUtc = now,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim()
        };

        _db.Appointments.Add(appointment);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (UniqueConstraintDetector.IsViolation(ex))
        {
            // Two requests passed the check above at the same moment; the unique index settled it.
            throw new ConflictException($"The slot on {startsAt:yyyy-MM-dd HH:mm} was booked by someone else a moment ago.");
        }

        return await LoadDtoAsync(appointment.Id, cancellationToken);
    }

    public async Task<AppointmentDto> GetByIdAsync(int id, CurrentUser currentUser, CancellationToken cancellationToken)
    {
        var appointment = await _db.Appointments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new NotFoundException("Appointment", id);

        EnsureCanAccess(appointment, currentUser);
        return await LoadDtoAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<AppointmentDto>> ListAsync(AppointmentQuery query, CurrentUser currentUser, CancellationToken cancellationToken)
    {
        var appointments = _db.Appointments.AsNoTracking();

        // Role scoping first: a patient only ever sees their own rows, a doctor only their own schedule,
        // whatever ids they put in the query string.
        if (currentUser.IsPatient)
        {
            var ownPatientId = currentUser.PatientId
                ?? throw new ForbiddenException("This account is not linked to a patient profile.");
            appointments = appointments.Where(a => a.PatientId == ownPatientId);
        }
        else if (currentUser.IsDoctor)
        {
            var ownDoctorId = currentUser.DoctorId
                ?? throw new ForbiddenException("This account is not linked to a doctor profile.");
            appointments = appointments.Where(a => a.DoctorId == ownDoctorId);
        }

        if (query.DoctorId is int doctorId)
        {
            appointments = appointments.Where(a => a.DoctorId == doctorId);
        }

        if (query.PatientId is int patientId)
        {
            appointments = appointments.Where(a => a.PatientId == patientId);
        }

        if (query.From is DateTime from)
        {
            appointments = appointments.Where(a => a.StartsAt >= NormalizeToUtc(from));
        }

        if (query.To is DateTime to)
        {
            appointments = appointments.Where(a => a.StartsAt < NormalizeToUtc(to));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            if (!Enum.TryParse<AppointmentStatus>(query.Status, ignoreCase: true, out var status) || !Enum.IsDefined(status))
            {
                throw new BusinessRuleException(
                    $"Unknown status '{query.Status}'. Use Booked, Completed or Cancelled.");
            }

            appointments = appointments.Where(a => a.Status == status);
        }

        return await appointments
            .OrderBy(a => a.StartsAt)
            .Select(ToDto)
            .ToListAsync(cancellationToken);
    }

    public async Task<AppointmentDto> CancelAsync(int id, CancelAppointmentRequest request, CurrentUser currentUser, CancellationToken cancellationToken)
    {
        var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new NotFoundException("Appointment", id);

        EnsureCanAccess(appointment, currentUser);

        if (appointment.Status == AppointmentStatus.Cancelled)
        {
            throw new ConflictException("This appointment is already cancelled.");
        }

        if (appointment.Status == AppointmentStatus.Completed)
        {
            throw new ConflictException("A completed appointment cannot be cancelled.");
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        if (appointment.StartsAt <= now)
        {
            throw new BusinessRuleException("An appointment that has already started cannot be cancelled.");
        }

        // Status Cancelled moves the row outside the filtered unique index, so the slot is bookable again.
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancelledAtUtc = now;
        appointment.CancellationReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("The appointment changed before cancellation could be saved.");
        }

        return await LoadDtoAsync(id, cancellationToken);
    }

    private static int ResolvePatientId(int? requestedPatientId, CurrentUser currentUser)
    {
        if (currentUser.IsPatient)
        {
            return currentUser.PatientId
                   ?? throw new ForbiddenException("This account is not linked to a patient profile.");
        }

        // Admin (or a doctor acting for the front desk) has to name the patient explicitly.
        return requestedPatientId
               ?? throw new BusinessRuleException("patientId is required when booking on behalf of a patient.");
    }

    private static void EnsureCanAccess(Appointment appointment, CurrentUser currentUser)
    {
        if (currentUser.IsAdmin)
        {
            return;
        }

        if (currentUser.IsPatient && appointment.PatientId == currentUser.PatientId)
        {
            return;
        }

        if (currentUser.IsDoctor && appointment.DoctorId == currentUser.DoctorId)
        {
            return;
        }

        throw new ForbiddenException("You do not have access to this appointment.");
    }

    private Task<AppointmentDto> LoadDtoAsync(int id, CancellationToken cancellationToken) =>
        _db.Appointments
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(ToDto)
            .FirstAsync(cancellationToken);

    private static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

    private static string DescribeUnbookableSlot(Doctor doctor, DateOnly date, DateTime requested, IReadOnlyList<DateTime> slotsForDate)
    {
        var worksThatDay = doctor.Schedules.Any(s => s.DayOfWeek == date.DayOfWeek);
        if (!worksThatDay)
        {
            return $"{doctor.FullName} does not work on {date.DayOfWeek}s.";
        }

        if (slotsForDate.Count == 0)
        {
            return $"{doctor.FullName} has no slots on {date:yyyy-MM-dd}.";
        }

        var available = string.Join(", ", slotsForDate.Select(slot => slot.ToString("HH:mm")));
        return $"{requested:HH:mm} is not one of {doctor.FullName}'s slots on {date:yyyy-MM-dd}. Slots that day: {available}.";
    }
}
