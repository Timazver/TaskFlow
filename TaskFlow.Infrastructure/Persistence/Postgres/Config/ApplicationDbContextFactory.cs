using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TaskFlow.Infrastructure.Persistence.Postgres.Config;

public sealed class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
      
        var dummyConnectionString = "Host=;Username=;Password=;Database=";
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(dummyConnectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
