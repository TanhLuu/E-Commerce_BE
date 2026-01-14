using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email)
               .IsRequired()
               .HasMaxLength(255);

        builder.HasIndex(x => x.Email).IsUnique();

        builder.Property(x => x.Password)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(x => x.FullName)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(x => x.Role)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.IsActive)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
               .HasColumnType("timestamp with time zone");

        builder.Property(x => x.UpdatedAt)
               .HasColumnType("timestamp with time zone");

        builder.HasMany(x => x.AuthTokens)
               .WithOne(x => x.User)
               .HasForeignKey(x => x.UserId);
    }
}
