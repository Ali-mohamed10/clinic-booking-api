using ClinicBooking.Api.Models;

namespace ClinicBooking.Api.Services;

public interface ISlotCalculator
{
    /// <summary>Every slot the doctor's working windows define for that date, in order, ignoring bookings and the clock.</summary>
    IReadOnlyList<DateTime> BuildSlotsForDate(Doctor doctor, IEnumerable<DoctorSchedule> schedules, DateOnly date);

    /// <summary>The subset of those slots a patient could still book: in the future and not already taken.</summary>
    IReadOnlyList<DateTime> GetAvailableSlots(
        Doctor doctor,
        IEnumerable<DoctorSchedule> schedules,
        IEnumerable<Appointment> liveAppointments,
        DateOnly date,
        DateTime nowUtc);
}
