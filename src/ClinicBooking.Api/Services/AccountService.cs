using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Data;
using ClinicBooking.Api.Dtos.Auth;
using ClinicBooking.Api.Exceptions;
using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Services;

public sealed class AccountService : IAccountService
{
    private readonly ClinicDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AccountService(ClinicDbContext db, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = Normalize(request.Email);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        // Same message for "no such account" and "wrong password": do not tell an attacker which emails exist.
        if (user is null || !user.IsActive || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return BuildResponse(user);
    }

    public async Task<LoginResponse> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken)
    {
        var email = Normalize(request.Email);

        if (await _db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new ConflictException($"An account with the email '{email}' already exists.");
        }

        if (await _db.Patients.AnyAsync(p => p.Email == email, cancellationToken))
        {
            throw new ConflictException($"A patient with the email '{email}' already exists.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var patient = new Patient
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            DateOfBirth = request.DateOfBirth
        };

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync(cancellationToken);

        var user = new User
        {
            Email = email,
            DisplayName = patient.FullName,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.Patient,
            PatientId = patient.Id
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return BuildResponse(user);
    }

    private LoginResponse BuildResponse(User user)
    {
        var (token, expiresAt) = _tokenService.CreateToken(user);

        return new LoginResponse
        {
            AccessToken = token,
            ExpiresAtUtc = expiresAt,
            Role = user.Role.ToString(),
            DisplayName = user.DisplayName
        };
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
