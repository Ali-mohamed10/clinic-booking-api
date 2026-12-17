using System.ComponentModel.DataAnnotations;

namespace ClinicBooking.Api.Dtos.Auth;

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(200)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;
}

public sealed class LoginResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string TokenType { get; init; } = "Bearer";
    public DateTime ExpiresAtUtc { get; init; }
    public string Role { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
}

public sealed class RegisterPatientRequest
{
    [Required, StringLength(120)]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; init; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string Phone { get; init; } = string.Empty;

    public DateOnly? DateOfBirth { get; init; }
}
