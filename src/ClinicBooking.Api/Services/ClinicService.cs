using ClinicBooking.Api.Data;
using ClinicBooking.Api.Dtos.Clinics;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Services;

public sealed class ClinicService : IClinicService
{
    private readonly ClinicDbContext _db;

    public ClinicService(ClinicDbContext db) => _db = db;

    public async Task<IReadOnlyList<ClinicDto>> GetAllAsync(CancellationToken cancellationToken) =>
        await _db.Clinics
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new ClinicDto
            {
                Id = c.Id,
                Name = c.Name,
                City = c.City,
                AddressLine = c.AddressLine,
                Phone = c.Phone,
                DoctorCount = c.Doctors.Count(d => d.IsActive)
            })
            .ToListAsync(cancellationToken);
}
