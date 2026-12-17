namespace ClinicBooking.Api.Data;

public static class SeedPolicy
{
    public const string ConfigurationKey = "Database:SeedDemoData";

    // Demo accounts have public passwords. Never seed them outside Development.
    public static bool ShouldSeedDemoData(IConfiguration configuration, IHostEnvironment environment) =>
        environment.IsDevelopment() && configuration.GetValue<bool>(ConfigurationKey);
}
