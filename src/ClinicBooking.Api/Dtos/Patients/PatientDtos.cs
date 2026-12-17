using System.ComponentModel.DataAnnotations;

namespace ClinicBooking.Api.Dtos.Patients;

public sealed class PatientDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public DateOnly? DateOfBirth { get; init; }
}

public sealed class CreatePatientRequest
{
    [Required, StringLength(120)]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; init; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string Phone { get; init; } = string.Empty;

    public DateOnly? DateOfBirth { get; init; }
}
