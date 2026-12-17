using ClinicBooking.Api.Models;

namespace ClinicBooking.Api.Data;

/// <summary>
/// Reference data that ships with the schema itself (EF Core HasData), so a fresh database is never empty.
/// Accounts are NOT here: their password hashes must be produced at runtime by the app's hasher (see DbSeeder).
/// </summary>
public static class SeedData
{
    public static readonly Clinic[] Clinics =
    {
        new() { Id = 1, Name = "Nile Clinic", City = "Giza", AddressLine = "Demo address, Giza", Phone = "+1 202 555 0101" },
        new() { Id = 2, Name = "Maadi Medical Center", City = "Cairo", AddressLine = "Demo address, Cairo", Phone = "+1 202 555 0102" }
    };

    public static readonly Doctor[] Doctors =
    {
        new() { Id = 1, ClinicId = 1, FullName = "Dr. Sara Hassan", Specialty = "Cardiology", Email = "sara.hassan@nileclinic.demo", Bio = "Cardiologist with 12 years of experience in preventive cardiology.", SlotDurationMinutes = 30, IsActive = true },
        new() { Id = 2, ClinicId = 1, FullName = "Dr. Omar Khaled", Specialty = "Pediatrics", Email = "omar.khaled@nileclinic.demo", Bio = "Pediatrician, newborn and child development clinics.", SlotDurationMinutes = 20, IsActive = true },
        new() { Id = 3, ClinicId = 2, FullName = "Dr. Mona Adel", Specialty = "Dermatology", Email = "mona.adel@maadimc.demo", Bio = "Dermatology and cosmetic skin treatments.", SlotDurationMinutes = 30, IsActive = true },
        new() { Id = 4, ClinicId = 2, FullName = "Dr. Youssef Nabil", Specialty = "Orthopedics", Email = "youssef.nabil@maadimc.demo", Bio = "Orthopedic surgery, sports injuries and joint care.", SlotDurationMinutes = 45, IsActive = true }
    };

    public static readonly DoctorSchedule[] DoctorSchedules =
    {
        // Dr. Sara Hassan: weekday mornings, 09:00-13:00
        new() { Id = 1, DoctorId = 1, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) },
        new() { Id = 2, DoctorId = 1, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) },
        new() { Id = 3, DoctorId = 1, DayOfWeek = DayOfWeek.Tuesday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) },
        new() { Id = 4, DoctorId = 1, DayOfWeek = DayOfWeek.Wednesday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) },
        new() { Id = 5, DoctorId = 1, DayOfWeek = DayOfWeek.Thursday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(13, 0, 0) },

        // Dr. Omar Khaled: Saturday/Tuesday mornings, Monday evening
        new() { Id = 6, DoctorId = 2, DayOfWeek = DayOfWeek.Saturday, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0) },
        new() { Id = 7, DoctorId = 2, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0) },
        new() { Id = 8, DoctorId = 2, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(20, 0, 0) },
        new() { Id = 9, DoctorId = 2, DayOfWeek = DayOfWeek.Tuesday, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0) },

        // Dr. Mona Adel
        new() { Id = 10, DoctorId = 3, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
        new() { Id = 11, DoctorId = 3, DayOfWeek = DayOfWeek.Wednesday, StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
        new() { Id = 12, DoctorId = 3, DayOfWeek = DayOfWeek.Thursday, StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(16, 0, 0) },

        // Dr. Youssef Nabil: split shift on Sunday
        new() { Id = 13, DoctorId = 4, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0) },
        new() { Id = 14, DoctorId = 4, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeSpan(17, 0, 0), EndTime = new TimeSpan(20, 0, 0) },
        new() { Id = 15, DoctorId = 4, DayOfWeek = DayOfWeek.Tuesday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0) }
    };

    public static readonly Patient[] Patients =
    {
        new() { Id = 1, FullName = "Ahmed Mahmoud", Email = "ahmed.mahmoud@example.com", Phone = "+1 202 555 0111", DateOfBirth = new DateOnly(1990, 4, 12) },
        new() { Id = 2, FullName = "Nour Ibrahim", Email = "nour.ibrahim@example.com", Phone = "+1 202 555 0112", DateOfBirth = new DateOnly(1995, 9, 3) },
        new() { Id = 3, FullName = "Hassan Ali", Email = "hassan.ali@example.com", Phone = "+1 202 555 0113", DateOfBirth = new DateOnly(1987, 1, 27) }
    };

    public static readonly Appointment[] Appointments =
    {
        // 2027-01-14 is a Thursday, so it sits inside Dr. Sara Hassan's working window. Kept as a live booking so the
        // demo accounts have something real to read and cancel.
        new()
        {
            Id = 1, DoctorId = 1, PatientId = 1,
            StartsAt = new DateTime(2027, 1, 14, 10, 0, 0, DateTimeKind.Utc),
            EndsAt = new DateTime(2027, 1, 14, 10, 30, 0, DateTimeKind.Utc),
            Status = AppointmentStatus.Booked,
            CreatedAtUtc = new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc),
            Notes = "Follow-up on blood pressure readings."
        },
        new()
        {
            Id = 2, DoctorId = 2, PatientId = 2,
            StartsAt = new DateTime(2027, 1, 17, 10, 0, 0, DateTimeKind.Utc),
            EndsAt = new DateTime(2027, 1, 17, 10, 20, 0, DateTimeKind.Utc),
            Status = AppointmentStatus.Cancelled,
            CreatedAtUtc = new DateTime(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc),
            CancelledAtUtc = new DateTime(2026, 12, 3, 11, 15, 0, DateTimeKind.Utc),
            CancellationReason = "Patient rescheduled."
        }
    };
}
