using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Dtos.Appointments;

namespace ClinicBooking.Api.Services;

public interface IAppointmentService
{
    Task<AppointmentDto> BookAsync(BookAppointmentRequest request, CurrentUser currentUser, CancellationToken cancellationToken);
    Task<AppointmentDto> GetByIdAsync(int id, CurrentUser currentUser, CancellationToken cancellationToken);
    Task<IReadOnlyList<AppointmentDto>> ListAsync(AppointmentQuery query, CurrentUser currentUser, CancellationToken cancellationToken);
    Task<AppointmentDto> CancelAsync(int id, CancelAppointmentRequest request, CurrentUser currentUser, CancellationToken cancellationToken);
}
