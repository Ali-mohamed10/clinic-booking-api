using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Data;

/// <summary>
/// Creates the demo accounts on startup. Kept out of HasData on purpose: a password hash needs a fresh random salt,
/// and HasData embeds constant values into the migration, which would make every install share one hash.
/// </summary>
public class DbSeeder
{
    private readonly ClinicDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(ClinicDbContext db, IPasswordHasher passwordHasher, ILogger<DbSeeder> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var accounts = new[]
        {
            new User
            {
                Email = "admin@clinic.demo",
                DisplayName = "Clinic Admin",
                PasswordHash = _passwordHasher.Hash("Admin@12345"),
                Role = UserRole.Admin
            },
            new User
            {
                Email = "doctor@clinic.demo",
                DisplayName = "Dr. Sara Hassan",
                PasswordHash = _passwordHasher.Hash("Doctor@12345"),
                Role = UserRole.Doctor,
                DoctorId = 1
            },
            new User
            {
                Email = "patient@clinic.demo",
                DisplayName = "Ahmed Mahmoud",
                PasswordHash = _passwordHasher.Hash("Patient@12345"),
                Role = UserRole.Patient,
                PatientId = 1
            }
        };

        _db.Users.AddRange(accounts);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seeded {Count} demo accounts.", accounts.Length);
    }
}
