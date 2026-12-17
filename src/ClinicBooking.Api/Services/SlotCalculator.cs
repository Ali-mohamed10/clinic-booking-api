using ClinicBooking.Api.Models;

namespace ClinicBooking.Api.Services;

/// <summary>
/// Turns a doctor's weekly working windows into concrete bookable times. One implementation is used both to render
/// availability and to validate a booking, so the API can never advertise a slot it would then refuse.
/// </summary>
public sealed class SlotCalculator : ISlotCalculator
{
    public IReadOnlyList<DateTime> BuildSlotsForDate(Doctor doctor, IEnumerable<DoctorSchedule> schedules, DateOnly date)
    {
        if (doctor.SlotDurationMinutes <= 0)
        {
            throw new InvalidOperationException($"Doctor {doctor.Id} has an invalid slot duration.");
        }

        var duration = TimeSpan.FromMinutes(doctor.SlotDurationMinutes);
        var slots = new List<DateTime>();

        foreach (var schedule in schedules.Where(s => s.DayOfWeek == date.DayOfWeek))
        {
            var windowStart = date.ToDateTime(TimeOnly.FromTimeSpan(schedule.StartTime), DateTimeKind.Utc);
            var windowEnd = date.ToDateTime(TimeOnly.FromTimeSpan(schedule.EndTime), DateTimeKind.Utc);

            for (var slot = windowStart; slot + duration <= windowEnd; slot = slot.Add(duration))
            {
                slots.Add(slot);
            }
        }

        return slots.Distinct().OrderBy(s => s).ToList();
    }

    public IReadOnlyList<DateTime> GetAvailableSlots(
        Doctor doctor,
        IEnumerable<DoctorSchedule> schedules,
        IEnumerable<Appointment> liveAppointments,
        DateOnly date,
        DateTime nowUtc)
    {
        var taken = liveAppointments
            .Where(a => a.Status != AppointmentStatus.Cancelled)
            .Select(a => a.StartsAt)
            .ToHashSet();

        return BuildSlotsForDate(doctor, schedules, date)
            .Where(slot => slot > nowUtc && !taken.Contains(slot))
            .ToList();
    }
}
