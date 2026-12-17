namespace ClinicBooking.Api.Dtos.Doctors;

public sealed class DoctorSummaryDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
    public int ClinicId { get; init; }
    public string ClinicName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public int SlotDurationMinutes { get; init; }
}

public sealed class ScheduleDto
{
    public DayOfWeek DayOfWeek { get; init; }
    public TimeSpan StartTime { get; init; }
    public TimeSpan EndTime { get; init; }
}

public sealed class DoctorDetailDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Bio { get; init; }
    public int ClinicId { get; init; }
    public string ClinicName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public int SlotDurationMinutes { get; init; }
    public IReadOnlyList<ScheduleDto> Schedules { get; init; } = Array.Empty<ScheduleDto>();
}

public sealed class SlotDto
{
    public int DoctorId { get; init; }
    public DateTime StartsAt { get; init; }
    public DateTime EndsAt { get; init; }
}
