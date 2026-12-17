namespace ClinicBooking.Api.Models;

public class Appointment
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }

    /// <summary>Slot start, stored in UTC (see README, "Design decisions - time").</summary>
    public DateTime StartsAt { get; set; }

    /// <summary>Slot end. Always StartsAt + the doctor's SlotDurationMinutes.</summary>
    public DateTime EndsAt { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public string? Notes { get; set; }

    public Doctor Doctor { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
}
