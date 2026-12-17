using System.Text;

namespace ClinicBooking.Api.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "ClinicBookingApi";
    public string Audience { get; set; } = "ClinicBookingApiClients";
    public string Key { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 120;

    /// <summary>Fail fast at startup instead of at the first sign-in attempt.</summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Key) || Encoding.UTF8.GetByteCount(Key) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key must be at least 32 bytes. Set it in appsettings.Development.json, user secrets, or the JWT__KEY environment variable.");
        }

        if (ExpiryMinutes <= 0)
        {
            throw new InvalidOperationException("Jwt:ExpiryMinutes must be greater than zero.");
        }
    }
}
