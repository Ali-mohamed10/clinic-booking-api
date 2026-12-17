using System.Security.Claims;
using ClinicBooking.Api.Exceptions;

namespace ClinicBooking.Api.Auth;

/// <summary>The caller, rebuilt from the JWT so services never trust ids sent in the request body.</summary>
public sealed record CurrentUser(int UserId, string Email, string Role, int? DoctorId, int? PatientId)
{
    public bool IsAdmin => Role == Roles.Admin;
    public bool IsDoctor => Role == Roles.Doctor;
    public bool IsPatient => Role == Roles.Patient;
}

public static class ClaimsPrincipalExtensions
{
    public static CurrentUser ToCurrentUser(this ClaimsPrincipal principal)
    {
        var subject = principal.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? throw new UnauthorizedException("The access token has no subject claim.");

        if (!int.TryParse(subject, out var userId))
        {
            throw new UnauthorizedException("The access token subject is not a valid user id.");
        }

        return new CurrentUser(
            userId,
            principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
            ParseNullableInt(principal.FindFirstValue(CustomClaimTypes.DoctorId)),
            ParseNullableInt(principal.FindFirstValue(CustomClaimTypes.PatientId)));
    }

    private static int? ParseNullableInt(string? value) =>
        int.TryParse(value, out var parsed) ? parsed : null;
}

public static class CustomClaimTypes
{
    public const string DoctorId = "doctor_id";
    public const string PatientId = "patient_id";
}
