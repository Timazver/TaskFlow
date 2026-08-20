using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Auth.Entities;
using TaskFlow.Domain.Project.Entities;
using TaskFlow.Domain.Users.Entities;

namespace TaskFlow.Infrastructure.Persistence.Postgres.EntityConfiguration;



public class ProjectEntityConfiguration : IEntityTypeConfiguration<ProjectEntity>
{
    public void Configure(EntityTypeBuilder<ProjectEntity> builder)
    {
        builder.ToTable("projects");
        builder.HasKey(a => a.Id);
        builder.Property(e => e.Name)
            .HasMaxLength(30)
            .IsRequired();
        builder.Property(e => e.Description)
            .HasMaxLength(255);
        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(e => e.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(a => a.CreatedAt).IsRequired();
    }
}