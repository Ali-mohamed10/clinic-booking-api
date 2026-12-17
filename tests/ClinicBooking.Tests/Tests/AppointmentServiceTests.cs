using ClinicBooking.Api.Data;
using ClinicBooking.Api.Dtos.Appointments;
using ClinicBooking.Api.Exceptions;
using ClinicBooking.Api.Models;
using ClinicBooking.Api.Services;
using ClinicBooking.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Tests.Tests;

/// <summary>Business rules of the booking flow, exercised against a real (SQLite) database.</summary>
public class AppointmentServiceTests : IDisposable
{
    private static readonly DateOnly Sunday = new(2026, 12, 13);      // Dr. Sara Hassan works 09:00-13:00
    private static readonly DateTime SundayFirstSlot = new(2026, 12, 13, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Friday = new(2026, 12, 18);      // she does not work Fridays

    private readonly TestDatabase _database = new();
    private readonly FixedTimeProvider _clock = FixedTimeProvider.At(2026, 12, 12, 8, 0);

    private AppointmentService CreateService(ClinicDbContext context) =>
        new(context, new SlotCalculator(), _clock);

    private static BookAppointmentRequest Booking(int doctorId, DateTime startsAt, int? patientId = null) => new()
    {
        DoctorId = doctorId,
        StartsAt = startsAt,
        PatientId = patientId
    };

    [Fact]
    public async Task BooksAFreeSlot()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var appointment = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);

        Assert.Equal(AppointmentStatus.Booked, appointment.Status);
        Assert.Equal(SundayFirstSlot, appointment.StartsAt);
        Assert.Equal(SundayFirstSlot.AddMinutes(30), appointment.EndsAt);
        Assert.Equal("Dr. Sara Hassan", appointment.DoctorName);
        Assert.Equal("Ahmed Mahmoud", appointment.PatientName);
    }

    [Fact]
    public async Task RefusesToBookTheSameSlotTwice()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);

        var error = await Assert.ThrowsAsync<ConflictException>(
            () => service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientTwo, default));

        Assert.Contains("already booked", error.Message);
    }

    [Fact]
    public async Task TheDatabaseItselfRejectsADuplicateLiveBooking()
    {
        // Bypasses the service entirely: this is the guarantee that survives two requests arriving at once.
        using var context = _database.CreateContext();

        context.Appointments.Add(new Appointment
        {
            DoctorId = 1, PatientId = 1, StartsAt = SundayFirstSlot, EndsAt = SundayFirstSlot.AddMinutes(30),
            Status = AppointmentStatus.Booked, CreatedAtUtc = _clock.GetUtcNow().UtcDateTime
        });
        context.Appointments.Add(new Appointment
        {
            DoctorId = 1, PatientId = 2, StartsAt = SundayFirstSlot, EndsAt = SundayFirstSlot.AddMinutes(30),
            Status = AppointmentStatus.Booked, CreatedAtUtc = _clock.GetUtcNow().UtcDateTime
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task CompletedAppointmentsStillReserveTheirTimeInTheDatabase()
    {
        using var context = _database.CreateContext();
        var booking = await CreateService(context).BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        var original = await context.Appointments.FindAsync(booking.Id);
        Assert.NotNull(original);
        original.Status = AppointmentStatus.Completed;
        await context.SaveChangesAsync();

        context.Appointments.Add(new Appointment
        {
            DoctorId = 1, PatientId = 2, StartsAt = SundayFirstSlot, EndsAt = SundayFirstSlot.AddMinutes(30),
            Status = AppointmentStatus.Booked, CreatedAtUtc = _clock.GetUtcNow().UtcDateTime
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task AStaleCancellationCannotOverwriteTheFirstCancellation()
    {
        using var context = _database.CreateContext();
        using var staleContext = _database.CreateContext();
        var service = CreateService(context);
        var booking = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        var stale = await staleContext.Appointments.FindAsync(booking.Id);
        Assert.NotNull(stale);
        await service.CancelAsync(booking.Id, new CancelAppointmentRequest { Reason = "First cancellation" }, TestUsers.PatientOne, default);

        stale.Status = AppointmentStatus.Cancelled;
        stale.CancellationReason = "Stale cancellation";
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => staleContext.SaveChangesAsync());
    }

    [Fact]
    public async Task TheDatabaseAllowsTheSlotOnceTheFirstBookingIsCancelled()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var first = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        await service.CancelAsync(first.Id, new CancelAppointmentRequest { Reason = "Feeling better" }, TestUsers.PatientOne, default);

        // Direct insert, past the service check: the filtered index no longer covers the cancelled row.
        context.Appointments.Add(new Appointment
        {
            DoctorId = 1, PatientId = 2, StartsAt = SundayFirstSlot, EndsAt = SundayFirstSlot.AddMinutes(30),
            Status = AppointmentStatus.Booked, CreatedAtUtc = _clock.GetUtcNow().UtcDateTime
        });

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CancellingFreesTheSlotForSomeoneElse()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var appointment = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);

        var doctorService = new DoctorService(context, new SlotCalculator(), _clock);
        var before = await doctorService.GetAvailableSlotsAsync(1, Sunday, default);
        Assert.DoesNotContain(before, slot => slot.StartsAt == SundayFirstSlot);

        var cancelled = await service.CancelAsync(
            appointment.Id,
            new CancelAppointmentRequest { Reason = "Rescheduling" },
            TestUsers.PatientOne,
            default);

        Assert.Equal(AppointmentStatus.Cancelled, cancelled.Status);
        Assert.NotNull(cancelled.CancelledAtUtc);
        Assert.Equal("Rescheduling", cancelled.CancellationReason);

        var after = await doctorService.GetAvailableSlotsAsync(1, Sunday, default);
        Assert.Contains(after, slot => slot.StartsAt == SundayFirstSlot);

        var rebooked = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientTwo, default);
        Assert.Equal(AppointmentStatus.Booked, rebooked.Status);
        Assert.Equal(2, rebooked.PatientId);
    }

    [Fact]
    public async Task CannotCancelTwice()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var appointment = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        await service.CancelAsync(appointment.Id, new CancelAppointmentRequest(), TestUsers.PatientOne, default);

        await Assert.ThrowsAsync<ConflictException>(
            () => service.CancelAsync(appointment.Id, new CancelAppointmentRequest(), TestUsers.PatientOne, default));
    }

    [Fact]
    public async Task CannotCancelAnAppointmentThatAlreadyStarted()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        // The seeded live booking is in the past relative to the service's "now" only if we move the clock forward.
        var laterClock = FixedTimeProvider.At(2027, 2, 1);
        var lateService = new AppointmentService(context, new SlotCalculator(), laterClock);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => lateService.CancelAsync(1, new CancelAppointmentRequest(), TestUsers.PatientOne, default));

        Assert.True(true);
        _ = service;
    }

    [Fact]
    public async Task APatientCannotCancelSomeoneElsesAppointment()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var appointment = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => service.CancelAsync(appointment.Id, new CancelAppointmentRequest(), TestUsers.PatientTwo, default));

        await Assert.ThrowsAsync<ForbiddenException>(
            () => service.GetByIdAsync(appointment.Id, TestUsers.PatientTwo, default));
    }

    [Fact]
    public async Task TheDoctorWhoOwnsTheAppointmentCanCancelIt()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var appointment = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        var cancelled = await service.CancelAsync(appointment.Id, new CancelAppointmentRequest { Reason = "Emergency" }, TestUsers.DoctorOne, default);

        Assert.Equal(AppointmentStatus.Cancelled, cancelled.Status);
    }

    [Theory]
    [InlineData(9, 15)]   // not on the 30 minute grid
    [InlineData(7, 0)]    // before the clinic opens
    [InlineData(12, 45)]  // would run past closing time
    public async Task RejectsTimesThatAreNotOneOfTheDoctorsSlots(int hour, int minute)
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var startsAt = new DateTime(2026, 12, 13, hour, minute, 0, DateTimeKind.Utc);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.BookAsync(Booking(1, startsAt), TestUsers.PatientOne, default));

        Assert.Contains("is not one of", error.Message);
    }

    [Fact]
    public async Task RejectsADayTheDoctorDoesNotWork()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var startsAt = new DateTime(2026, 12, 18, 9, 0, 0, DateTimeKind.Utc);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.BookAsync(Booking(1, startsAt), TestUsers.PatientOne, default));

        Assert.Contains("does not work on Fridays", error.Message);
    }

    [Fact]
    public async Task RejectsABookingInThePast()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var startsAt = new DateTime(2026, 12, 6, 9, 0, 0, DateTimeKind.Utc); // a Sunday, but last week

        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.BookAsync(Booking(1, startsAt), TestUsers.PatientOne, default));

        Assert.Contains("past", error.Message);
    }

    [Fact]
    public async Task RejectsAnUnknownDoctor()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        await Assert.ThrowsAsync<NotFoundException>(
            () => service.BookAsync(Booking(999, SundayFirstSlot), TestUsers.PatientOne, default));
    }

    [Fact]
    public async Task AnAdminMustSayWhichPatientTheBookingIsFor()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.Admin, default));

        var forPatientTwo = await service.BookAsync(Booking(1, SundayFirstSlot, patientId: 2), TestUsers.Admin, default);
        Assert.Equal(2, forPatientTwo.PatientId);
    }

    [Fact]
    public async Task APatientOnlySeesTheirOwnAppointments()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        await service.BookAsync(Booking(1, SundayFirstSlot.AddMinutes(30)), TestUsers.PatientTwo, default);

        var mine = await service.ListAsync(new AppointmentQuery(), TestUsers.PatientOne, default);
        var other = await service.ListAsync(new AppointmentQuery(), TestUsers.PatientTwo, default);

        Assert.All(mine, appointment => Assert.Equal(1, appointment.PatientId));
        Assert.All(other, appointment => Assert.Equal(2, appointment.PatientId));
    }

    [Fact]
    public async Task ADoctorOnlySeesTheirOwnSchedule()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        await service.BookAsync(Booking(2, new DateTime(2026, 12, 13, 10, 0, 0, DateTimeKind.Utc)), TestUsers.PatientTwo, default);

        var schedule = await service.ListAsync(new AppointmentQuery(), TestUsers.DoctorOne, default);

        Assert.All(schedule, appointment => Assert.Equal(1, appointment.DoctorId));
    }

    [Fact]
    public async Task AnAdminSeesEverythingAndCanFilterByStatus()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        var first = await service.BookAsync(Booking(1, SundayFirstSlot), TestUsers.PatientOne, default);
        await service.BookAsync(Booking(1, SundayFirstSlot.AddMinutes(30)), TestUsers.PatientTwo, default);
        await service.CancelAsync(first.Id, new CancelAppointmentRequest(), TestUsers.PatientOne, default);

        var all = await service.ListAsync(new AppointmentQuery(), TestUsers.Admin, default);
        var cancelled = await service.ListAsync(new AppointmentQuery { Status = "Cancelled" }, TestUsers.Admin, default);

        Assert.Equal(4, all.Count); // two seeded rows plus the two booked above
        Assert.Single(cancelled, appointment => appointment.Id == first.Id);
    }

    [Fact]
    public async Task RejectsAnUnknownStatusFilter()
    {
        using var context = _database.CreateContext();
        var service = CreateService(context);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.ListAsync(new AppointmentQuery { Status = "Postponed" }, TestUsers.Admin, default));
    }

    public void Dispose() => _database.Dispose();
}
