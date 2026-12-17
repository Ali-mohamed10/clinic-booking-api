namespace ClinicBooking.Api.Dtos.Clinics;

public sealed class ClinicDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string AddressLine { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public int DoctorCount { get; init; }
}
