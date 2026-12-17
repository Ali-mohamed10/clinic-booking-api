using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Dtos.Auth;
using ClinicBooking.Api.Exceptions;
using ClinicBooking.Api.Services;
using ClinicBooking.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ClinicBooking.Tests.Tests;

public class AuthTests : IDisposable
{
    private static readonly JwtOptions Options = new()
    {
        Issuer = "ClinicBookingApi",
        Audience = "ClinicBookingApiClients",
        Key = "test-only-signing-key-0123456789abcdef0123456789",
        ExpiryMinutes = 60
    };

    private readonly TestDatabase _database = new();
    private readonly IPasswordHasher _hasher = new Pbkdf2PasswordHasher();
    private readonly FixedTimeProvider _clock = FixedTimeProvider.At(2026, 12, 12, 8, 0);

    private AccountService CreateService(ClinicBooking.Api.Data.ClinicDbContext context) =>
        new(context, _hasher, new TokenService(Microsoft.Extensions.Options.Options.Create(Options), _clock));

    [Fact]
    public void HashesAreSaltedAndVerifyCorrectly()
    {
        var first = _hasher.Hash("Patient@12345");
        var second = _hasher.Hash("Patient@12345");

        Assert.NotEqual(first, second);                       // random salt per hash
        Assert.True(_hasher.Verify("Patient@12345", first));
        Assert.False(_hasher.Verify("patient@12345", first));  // case sensitive
        Assert.False(_hasher.Verify("Patient@12345", "not-a-hash"));
    }

    [Fact]
    public async Task SignsInASeededAccountAndIssuesARoleClaim()
    {
        using var context = _database.CreateContext();
        context.Users.AddRange(
            new ClinicBooking.Api.Models.User
            {
                Email = "patient@clinic.demo",
                DisplayName = "Ahmed Mahmoud",
                PasswordHash = _hasher.Hash("Patient@12345"),
                Role = ClinicBooking.Api.Models.UserRole.Patient,
                PatientId = 1
            },
            new ClinicBooking.Api.Models.User
            {
                Email = "admin@clinic.demo",
                DisplayName = "Clinic Admin",
                PasswordHash = _hasher.Hash("Admin@12345"),
                Role = ClinicBooking.Api.Models.UserRole.Admin
            });
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var patient = await service.LoginAsync(new LoginRequest { Email = "PATIENT@clinic.demo ", Password = "Patient@12345" }, default);

        Assert.False(string.IsNullOrWhiteSpace(patient.AccessToken));
        Assert.Equal("Patient", patient.Role);
        Assert.Equal("Ahmed Mahmoud", patient.DisplayName);
        Assert.True(patient.ExpiresAtUtc > _clock.GetUtcNow().UtcDateTime);

        var admin = await service.LoginAsync(new LoginRequest { Email = "admin@clinic.demo", Password = "Admin@12345" }, default);
        Assert.Equal("Admin", admin.Role);
        Assert.NotEqual(patient.AccessToken, admin.AccessToken);
    }

    [Fact]
    public async Task RejectsAWrongPassword()
    {
        using var context = _database.CreateContext();
        context.Users.Add(new ClinicBooking.Api.Models.User
        {
            Email = "patient@clinic.demo",
            DisplayName = "Ahmed Mahmoud",
            PasswordHash = _hasher.Hash("Patient@12345"),
            Role = ClinicBooking.Api.Models.UserRole.Patient,
            PatientId = 1
        });
        await context.SaveChangesAsync();

        var service = CreateService(context);

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => service.LoginAsync(new LoginRequest { Email = "patient@clinic.demo", Password = "WrongPassword1" }, default));
    }

    [Fact]
    public async Task RejectsAnUnknownEmailWithTheSameMessage()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var unknown = await Assert.ThrowsAsync<UnauthorizedException>(
            () => service.LoginAsync(new LoginRequest { Email = "nobody@clinic.demo", Password = "Whatever@123" }, default));

        Assert.Equal("Invalid email or password.", unknown.Message);
    }

    [Fact]
    public async Task RegistersAPatientWithAProfileAndALogin()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var response = await service.RegisterPatientAsync(new RegisterPatientRequest
        {
            FullName = "Salma Youssef",
            Email = "Salma.Youssef@Example.com",
            Password = "Salma@12345",
            Phone = "+20 100 555 6677",
            DateOfBirth = new DateOnly(1998, 6, 21)
        }, default);

        Assert.Equal("Patient", response.Role);

        var patient = await context.Patients.SingleAsync(p => p.Email == "salma.youssef@example.com");
        var user = await context.Users.SingleAsync(u => u.Email == "salma.youssef@example.com");
        Assert.Equal(patient.Id, user.PatientId);
        Assert.Equal("Salma Youssef", user.DisplayName);
    }

    [Fact]
    public async Task RefusesToRegisterTheSameEmailTwice()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var request = new RegisterPatientRequest
        {
            FullName = "Salma Youssef",
            Email = "salma@example.com",
            Password = "Salma@12345",
            Phone = "+20 100 555 6677"
        };

        await service.RegisterPatientAsync(request, default);

        await Assert.ThrowsAsync<ConflictException>(() => service.RegisterPatientAsync(request, default));
    }

    public void Dispose() => _database.Dispose();
}
