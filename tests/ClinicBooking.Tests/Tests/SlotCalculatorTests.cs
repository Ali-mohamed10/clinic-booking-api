using ClinicBooking.Api.Data;
using ClinicBooking.Api.Models;
using ClinicBooking.Api.Services;
using ClinicBooking.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Tests.Tests;

public class SlotCalculatorTests
{
    private readonly ISlotCalculator _calculator = new SlotCalculator();

    [Fact]
    public void BuildsSlotsFromTheWorkingWindow()
    {
        var doctor = new Doctor { Id = 1, SlotDurationMinutes = 30 };
        var schedules = new[]
        {
            new DoctorSchedule { DoctorId = 1, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) }
        };

        var slots = _calculator.BuildSlotsForDate(doctor, schedules, new DateOnly(2026, 12, 13));

        Assert.Equal(8, slots.Count);
        Assert.Equal(new DateTime(2026, 12, 13, 9, 0, 0, DateTimeKind.Utc), slots[0]);
        Assert.Equal(new DateTime(2026, 12, 13, 12, 30, 0, DateTimeKind.Utc), slots[^1]);
    }

    [Fact]
    public void HonoursADifferentSlotDuration()
    {
        var doctor = new Doctor { Id = 2, SlotDurationMinutes = 20 };
        var schedules = new[]
        {
            new DoctorSchedule { DoctorId = 2, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(11, 0, 0) }
        };

        var slots = _calculator.BuildSlotsForDate(doctor, schedules, new DateOnly(2026, 12, 13));

        Assert.Equal(3, slots.Count);
    }

    [Fact]
    public void SupportsSplitShiftsOnTheSameDay()
    {
        var doctor = new Doctor { Id = 4, SlotDurationMinutes = 45 };
        var schedules = new[]
        {
            new DoctorSchedule { DoctorId = 4, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0) },
            new DoctorSchedule { DoctorId = 4, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(17, 0, 0), EndTime = new TimeSpan(20, 0, 0) }
        };

        var slots = _calculator.BuildSlotsForDate(doctor, schedules, new DateOnly(2026, 12, 13));

        Assert.Equal(8, slots.Count);
        Assert.Contains(new DateTime(2026, 12, 13, 9, 0, 0, DateTimeKind.Utc), slots);
        Assert.Contains(new DateTime(2026, 12, 13, 19, 15, 0, DateTimeKind.Utc), slots);
    }

    [Fact]
    public void ReturnsNothingOnADayTheDoctorDoesNotWork()
    {
        var doctor = new Doctor { Id = 1, SlotDurationMinutes = 30 };
        var schedules = new[]
        {
            new DoctorSchedule { DoctorId = 1, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) }
        };

        // 2026-12-18 is a Friday
        var slots = _calculator.BuildSlotsForDate(doctor, schedules, new DateOnly(2026, 12, 18));

        Assert.Empty(slots);
    }

    [Fact]
    public void AvailableSlotsExcludePastAndBookedOnes()
    {
        var doctor = new Doctor { Id = 1, SlotDurationMinutes = 30 };
        var schedules = new[]
        {
            new DoctorSchedule { DoctorId = 1, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) }
        };

        var booked = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            StartsAt = new DateTime(2026, 12, 13, 10, 0, 0, DateTimeKind.Utc),
            Status = AppointmentStatus.Booked
        };

        var now = new DateTime(2026, 12, 13, 9, 30, 0, DateTimeKind.Utc);
        var slots = _calculator.GetAvailableSlots(doctor, schedules, new[] { booked }, new DateOnly(2026, 12, 13), now);

        Assert.DoesNotContain(new DateTime(2026, 12, 13, 9, 0, 0, DateTimeKind.Utc), slots);  // already started
        Assert.DoesNotContain(new DateTime(2026, 12, 13, 10, 0, 0, DateTimeKind.Utc), slots); // booked
        Assert.Contains(new DateTime(2026, 12, 13, 10, 30, 0, DateTimeKind.Utc), slots);
    }
}
