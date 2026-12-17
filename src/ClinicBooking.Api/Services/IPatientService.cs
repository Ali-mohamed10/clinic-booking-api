using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Dtos.Patients;

namespace ClinicBooking.Api.Services;

public interface IPatientService
{
    Task<IReadOnlyList<PatientDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<PatientDto> GetByIdAsync(int id, CurrentUser currentUser, CancellationToken cancellationToken);
    Task<PatientDto> CreateAsync(CreatePatientRequest request, CancellationToken cancellationToken);
}
