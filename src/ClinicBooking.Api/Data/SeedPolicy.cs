namespace ClinicBooking.Api.Data;

public static class SeedPolicy
{
    public const string ConfigurationKey = "Database:SeedDemoData";

    /// <summary>
    /// Explicit opt-in for a public demo deployment whose demo logins are meant to be shared.
    /// Without it the published-password accounts stay Development-only.
    /// </summary>
    public const string AllowDemoAccountsKey = "Database:AllowDemoAccounts";

    // Demo accounts have public passwords. Never seed them outside Development unless the
    // deployment declares itself a demo with Database:AllowDemoAccounts.
    public static bool ShouldSeedDemoData(IConfiguration configuration, IHostEnvironment environment) =>
        configuration.GetValue<bool>(ConfigurationKey) &&
        (environment.IsDevelopment() || configuration.GetValue<bool>(AllowDemoAccountsKey));
}
