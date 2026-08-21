using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Project.Entities;
using TaskFlow.Domain.Users.Entities;

namespace TaskFlow.Infrastructure.Persistence.Postgres.EntityConfiguration;

public class ProjectMemberEntityConfiguration : IEntityTypeConfiguration<ProjectMemberEntity>
{
    public void Configure(EntityTypeBuilder<ProjectMemberEntity> builder)
    {
        builder.HasKey(e =>
        new
        {
            e.UserId,
            e.ProjectId
        });
        builder
            .HasOne<ProjectEntity>().
            WithMany()
            .HasForeignKey(e => e.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(e => e.UserId);
        builder.Property(e => e.Role)
            .HasConversion<string>();
        builder.Property(e => e.JoinedAt)
            .IsRequired();

    }
}