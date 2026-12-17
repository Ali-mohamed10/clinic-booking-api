using ClinicBooking.Api.Models;

namespace ClinicBooking.Api.Auth;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}
