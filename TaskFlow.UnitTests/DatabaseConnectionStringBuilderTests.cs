using Microsoft.Extensions.Configuration;
using TaskFlow.Infrastructure.Persistence.Postgres.Config;

namespace TaskFlow.UnitTests;

public class DatabaseConnectionStringBuilderTests
{
    [Fact]
    public void Build_WhenAllSettingsArePresent_ReturnsExpectedConnectionString()
    {
        var configuration = CreateConfiguration(new Dictionary<string, string?>
        {
            ["DB_HOST"] = "db.internal",
            ["DB_PORT"] = "5433",
            ["DB_NAME"] = "taskflow",
            ["DB_USER"] = "taskflow_user",
            ["DB_PASS"] = "p@ss;word"
        });

        var result = DatabaseConnectionStringBuilder.Build(configuration);

        Assert.Equal(
            "Host=db.internal;Port=5433;Database=taskflow;Username=taskflow_user;Password=\"p@ss;word\"",
            result);
    }

    [Fact]
    public void Build_WhenDatabaseNameIsMissing_ThrowsClearException()
    {
        var configuration = CreateConfiguration(new Dictionary<string, string?>
        {
            ["DB_HOST"] = "localhost",
            ["DB_USER"] = "postgres",
            ["DB_PASS"] = "postgres"
        });

        var exception = Assert.Throws<InvalidOperationException>(
            () => DatabaseConnectionStringBuilder.Build(configuration));

        Assert.Equal("DB_NAME is missing", exception.Message);
    }

    private static IConfiguration CreateConfiguration(
        Dictionary<string, string?> values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
}
