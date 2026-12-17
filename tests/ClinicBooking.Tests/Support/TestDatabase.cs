using ClinicBooking.Api.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Tests.Support;

/// <summary>
/// A throwaway database per test: SQLite in memory, same model, same filtered unique index as SQL Server.
/// SQLite is used because the double-booking guarantee is a database index, and the in-memory EF provider
/// does not enforce indexes at all - a test on it would pass whether or not the rule works.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<ClinicDbContext> _options;

    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<ClinicDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public ClinicDbContext CreateContext() => new(_options);

    public void Dispose() => _connection.Dispose();
}

/// <summary>A clock the tests control, so "in the past" and "in the future" never depend on when the suite runs.</summary>
public sealed class FixedTimeProvider : TimeProvider
{
    private readonly DateTimeOffset _now;

    public FixedTimeProvider(DateTimeOffset now) => _now = now;

    public override DateTimeOffset GetUtcNow() => _now;

    public static FixedTimeProvider At(int year, int month, int day, int hour = 8, int minute = 0) =>
        new(new DateTimeOffset(year, month, day, hour, minute, 0, TimeSpan.Zero));
}

public static class TestUsers
{
    public static readonly ClinicBooking.Api.Auth.CurrentUser Admin =
        new(1, "admin@clinic.demo", ClinicBooking.Api.Auth.Roles.Admin, null, null);

    public static readonly ClinicBooking.Api.Auth.CurrentUser DoctorOne =
        new(2, "doctor@clinic.demo", ClinicBooking.Api.Auth.Roles.Doctor, 1, null);

    public static readonly ClinicBooking.Api.Auth.CurrentUser PatientOne =
        new(3, "patient@clinic.demo", ClinicBooking.Api.Auth.Roles.Patient, null, 1);

    public static readonly ClinicBooking.Api.Auth.CurrentUser PatientTwo =
        new(4, "nour@example.com", ClinicBooking.Api.Auth.Roles.Patient, null, 2);
}
