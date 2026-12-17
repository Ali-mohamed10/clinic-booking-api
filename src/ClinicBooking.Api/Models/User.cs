namespace ClinicBooking.Api.Models;

/// <summary>An account that can sign in. Patients and doctors are linked to their profile row.</summary>
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    public int? DoctorId { get; set; }
    public int? PatientId { get; set; }

    public Doctor? Doctor { get; set; }
    public Patient? Patient { get; set; }
}
