using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Data;
using ClinicBooking.Api.Dtos.Patients;
using ClinicBooking.Api.Exceptions;
using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Services;

public sealed class PatientService : IPatientService
{
    private readonly ClinicDbContext _db;

    public PatientService(ClinicDbContext db) => _db = db;

    public async Task<IReadOnlyList<PatientDto>> GetAllAsync(CancellationToken cancellationToken) =>
        await _db.Patients
            .AsNoTracking()
            .OrderBy(p => p.FullName)
            .Select(p => new PatientDto
            {
                Id = p.Id,
                FullName = p.FullName,
                Email = p.Email,
                Phone = p.Phone,
                DateOfBirth = p.DateOfBirth
            })
            .ToListAsync(cancellationToken);

    public async Task<PatientDto> GetByIdAsync(int id, CurrentUser currentUser, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAdmin && currentUser.PatientId != id)
        {
            throw new ForbiddenException("You can only read your own patient record.");
        }

        var patient = await _db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Patient", id);

        return new PatientDto
        {
            Id = patient.Id,
            FullName = patient.FullName,
            Email = patient.Email,
            Phone = patient.Phone,
            DateOfBirth = patient.DateOfBirth
        };
    }

    public async Task<PatientDto> CreateAsync(CreatePatientRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.Patients.AnyAsync(p => p.Email == email, cancellationToken))
        {
            throw new ConflictException($"A patient with the email '{email}' already exists.");
        }

        var patient = new Patient
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            DateOfBirth = request.DateOfBirth
        };

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync(cancellationToken);

        return new PatientDto
        {
            Id = patient.Id,
            FullName = patient.FullName,
            Email = patient.Email,
            Phone = patient.Phone,
            DateOfBirth = patient.DateOfBirth
        };
    }
}
