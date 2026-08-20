using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Auth.Entities;
using TaskFlow.Domain.Project.Entities;
using TaskFlow.Domain.Users.Entities;

namespace TaskFlow.Infrastructure.Persistence.Postgres.Config;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users { get; set; } = null!;
    public DbSet<AuthCredentials> AuthCredentials { get; set; } = null!;
    public DbSet<ProjectEntity> Projects { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
