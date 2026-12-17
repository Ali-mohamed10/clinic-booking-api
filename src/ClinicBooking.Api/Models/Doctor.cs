namespace ClinicBooking.Api.Models;

public class Doctor
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Bio { get; set; }

    /// <summary>Length of one bookable slot, in minutes.</summary>
    public int SlotDurationMinutes { get; set; } = 30;

    public bool IsActive { get; set; } = true;

    public Clinic Clinic { get; set; } = null!;
    public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
