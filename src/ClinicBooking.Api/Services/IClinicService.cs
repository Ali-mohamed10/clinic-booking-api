using ClinicBooking.Api.Dtos.Clinics;

namespace ClinicBooking.Api.Services;

public interface IClinicService
{
    Task<IReadOnlyList<ClinicDto>> GetAllAsync(CancellationToken cancellationToken);
}
