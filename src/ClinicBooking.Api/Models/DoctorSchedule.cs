namespace ClinicBooking.Api.Models;

/// <summary>One recurring working window for a doctor, e.g. Sunday 09:00-13:00. A doctor may have two windows on the same day.</summary>
public class DoctorSchedule
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public Doctor Doctor { get; set; } = null!;
}
