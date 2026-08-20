using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Domain.Auth.Entities;
using Microsoft.AspNetCore.Identity;
using TaskFlow.Infrastructure.Persistence.Postgres.Config;

namespace TaskFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(DatabaseConnectionStringBuilder.Build(configuration)));

        services.AddScoped<IPasswordHasher<AuthCredentials>, PasswordHasher<AuthCredentials>>();

        return services;
    }
}