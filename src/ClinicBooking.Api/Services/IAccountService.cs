using ClinicBooking.Api.Dtos.Auth;

namespace ClinicBooking.Api.Services;

public interface IAccountService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<LoginResponse> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken);
}
