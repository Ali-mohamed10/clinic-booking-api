using ClinicBooking.Api.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace ClinicBooking.Tests.Tests;

/// <summary>
/// The demo logins have published passwords, so the decision to create them is pinned by tests rather than
/// left to whichever configuration file happens to be loaded.
/// </summary>
public class SeedPolicyTests
{
    private sealed class StubEnvironment : IHostEnvironment
    {
        public StubEnvironment(string environmentName) => EnvironmentName = environmentName;

        public string EnvironmentName { get; set; }
        public string ApplicationName { get; set; } = "ClinicBooking.Api";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private static IConfiguration Configuration(bool? seedDemoData) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(seedDemoData is null
                ? new Dictionary<string, string?>()
                : new Dictionary<string, string?> { [SeedPolicy.ConfigurationKey] = seedDemoData.Value.ToString() })
            .Build();

    [Fact]
    public void DevelopmentWithoutAnExplicitSettingDoesNotSeed()
    {
        Assert.False(SeedPolicy.ShouldSeedDemoData(Configuration(null), new StubEnvironment(Environments.Development)));
    }

    [Fact]
    public void ProductionWithoutAnExplicitSettingDoesNotSeed()
    {
        Assert.False(SeedPolicy.ShouldSeedDemoData(Configuration(null), new StubEnvironment(Environments.Production)));
    }

    [Fact]
    public void StagingWithoutAnExplicitSettingDoesNotSeed()
    {
        Assert.False(SeedPolicy.ShouldSeedDemoData(Configuration(null), new StubEnvironment("Staging")));
    }

    [Fact]
    public void AnExplicitOnDoesNotOverrideProduction()
    {
        Assert.False(SeedPolicy.ShouldSeedDemoData(Configuration(true), new StubEnvironment(Environments.Production)));
    }

    [Fact]
    public void DevelopmentWithExplicitOnSeeds()
    {
        Assert.True(SeedPolicy.ShouldSeedDemoData(Configuration(true), new StubEnvironment(Environments.Development)));
    }

    [Fact]
    public void AnExplicitOffWinsInDevelopment()
    {
        Assert.False(SeedPolicy.ShouldSeedDemoData(Configuration(false), new StubEnvironment(Environments.Development)));
    }
}
