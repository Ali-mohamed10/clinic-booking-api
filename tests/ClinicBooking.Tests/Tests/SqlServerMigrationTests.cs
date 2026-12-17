using ClinicBooking.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ClinicBooking.Tests.Tests;

public class SqlServerMigrationTests
{
    [Fact]
    public void InitialSqlServerMigrationCreatesTheFilteredUniqueIndex()
    {
        // Generate SQL offline from the committed migration, not just from the current model.
        var options = new DbContextOptionsBuilder<ClinicDbContext>()
            .UseSqlServer("Server=localhost;Database=ClinicBookingDb;Integrated Security=True")
            .Options;
        using var db = new ClinicDbContext(options);
        var sql = db.GetService<IMigrator>().GenerateScript();

        Assert.Contains("CREATE UNIQUE INDEX [IX_Appointments_DoctorId_StartsAt_NotCancelled]", sql);
        Assert.Contains("([DoctorId], [StartsAt]) WHERE [Status] <> 2", sql);
    }
}
