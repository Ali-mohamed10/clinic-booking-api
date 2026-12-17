using ClinicBooking.Api.Data;
using ClinicBooking.Api.Dtos.Doctors;
using ClinicBooking.Api.Exceptions;
using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Services;

public sealed class DoctorService : IDoctorService
{
    private readonly ClinicDbContext _db;
    private readonly ISlotCalculator _slotCalculator;
    private readonly TimeProvider _timeProvider;

    public DoctorService(ClinicDbContext db, ISlotCalculator slotCalculator, TimeProvider timeProvider)
    {
        _db = db;
        _slotCalculator = slotCalculator;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<DoctorSummaryDto>> GetAllAsync(string? specialty, int? clinicId, CancellationToken cancellationToken)
    {
        var query = _db.Doctors.AsNoTracking().Where(d => d.IsActive);

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            var term = specialty.Trim().ToLowerInvariant();
            query = query.Where(d => d.Specialty.ToLower().Contains(term));
        }

        if (clinicId is int id)
        {
            query = query.Where(d => d.ClinicId == id);
        }

        return await query
            .OrderBy(d => d.FullName)
            .Select(d => new DoctorSummaryDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Specialty = d.Specialty,
                ClinicId = d.ClinicId,
                ClinicName = d.Clinic.Name,
                City = d.Clinic.City,
                SlotDurationMinutes = d.SlotDurationMinutes
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<DoctorDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var doctor = await _db.Doctors
            .AsNoTracking()
            .Include(d => d.Clinic)
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken)
            ?? throw new NotFoundException("Doctor", id);

        return new DoctorDetailDto
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Specialty = doctor.Specialty,
            Email = doctor.Email,
            Bio = doctor.Bio,
            ClinicId = doctor.ClinicId,
            ClinicName = doctor.Clinic.Name,
            City = doctor.Clinic.City,
            SlotDurationMinutes = doctor.SlotDurationMinutes,
            Schedules = doctor.Schedules
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .Select(s => new ScheduleDto { DayOfWeek = s.DayOfWeek, StartTime = s.StartTime, EndTime = s.EndTime })
                .ToList()
        };
    }

    public async Task<IReadOnlyList<SlotDto>> GetAvailableSlotsAsync(int doctorId, DateOnly date, CancellationToken cancellationToken)
    {
        var doctor = await _db.Doctors
            .AsNoTracking()
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.Id == doctorId, cancellationToken)
            ?? throw new NotFoundException("Doctor", doctorId);

        var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        var liveAppointments = await _db.Appointments
            .AsNoTracking()
            .Where(a => a.DoctorId == doctorId
                        && a.StartsAt >= dayStart
                        && a.StartsAt < dayEnd
                        && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync(cancellationToken);

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var slots = _slotCalculator.GetAvailableSlots(doctor, doctor.Schedules, liveAppointments, date, now);

        return slots
            .Select(slot => new SlotDto
            {
                DoctorId = doctor.Id,
                StartsAt = slot,
                EndsAt = slot.AddMinutes(doctor.SlotDurationMinutes)
            })
            .ToList();
    }
}
