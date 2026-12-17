using System.ComponentModel.DataAnnotations;
using ClinicBooking.Api.Models;

namespace ClinicBooking.Api.Dtos.Appointments;

public sealed class BookAppointmentRequest
{
    [Range(1, int.MaxValue)]
    public int DoctorId { get; init; }

    /// <summary>Slot start. Must line up with one of the doctor's slots for that day.</summary>
    public DateTime StartsAt { get; init; }

    /// <summary>Only used by an admin booking on a patient's behalf; a patient's own id is taken from the token.</summary>
    public int? PatientId { get; init; }

    [StringLength(500)]
    public string? Notes { get; init; }
}

public sealed class CancelAppointmentRequest
{
    [StringLength(300)]
    public string? Reason { get; init; }
}

public sealed class AppointmentQuery
{
    public int? DoctorId { get; init; }
    public int? PatientId { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public string? Status { get; init; }
}

public sealed class AppointmentDto
{
    public int Id { get; init; }
    public int DoctorId { get; init; }
    public string DoctorName { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public DateTime StartsAt { get; init; }
    public DateTime EndsAt { get; init; }
    public AppointmentStatus Status { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? CancelledAtUtc { get; init; }
    public string? CancellationReason { get; init; }
    public string? Notes { get; init; }
}
