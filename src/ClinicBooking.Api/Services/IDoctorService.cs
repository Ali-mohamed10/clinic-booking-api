using ClinicBooking.Api.Dtos.Doctors;

namespace ClinicBooking.Api.Services;

public interface IDoctorService
{
    Task<IReadOnlyList<DoctorSummaryDto>> GetAllAsync(string? specialty, int? clinicId, CancellationToken cancellationToken);
    Task<DoctorDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<SlotDto>> GetAvailableSlotsAsync(int doctorId, DateOnly date, CancellationToken cancellationToken);
}
