using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Users.Entities;

namespace TaskFlow.Infrastructure.Persistence.Postgres.EntityConfiguration;

public class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("users");
        builder.HasIndex(n => n.Email).IsUnique();
        builder.HasKey(u => u.Id);
        builder.Property(u => u.FirstName)
            .IsRequired();
        builder.Property(u => u.LastName)
            .IsRequired();
        builder.Property(u => u.Email)
            .IsRequired();
        builder.Property(u => u.IsActive)
            .HasDefaultValue(true);
        builder.Property(u => u.Role)
            .HasConversion<string>()
            .IsRequired();
        builder.Property(u => u.CreatedAt).IsRequired();
    }
}
