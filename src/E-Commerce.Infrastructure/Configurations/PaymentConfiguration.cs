// Infrastructure/Configurations/PaymentConfiguration.cs
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payment");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
               .HasPrecision(15, 2)
               .IsRequired();

        builder.Property(x => x.Method)
               .HasConversion<string>()
               .IsRequired();

        builder.Property(x => x.Status)
               .HasConversion<string>()
               .IsRequired();

        builder.Property(x => x.OrderCode)
               .IsRequired();

        builder.HasIndex(x => x.OrderCode).IsUnique();

        builder.Property(x => x.CreatedAt)
               .HasColumnType("timestamp with time zone");

        builder.Property(x => x.ExpiredAt)
               .HasColumnType("timestamp with time zone");

        builder.HasOne(x => x.Order)
               .WithMany(o => o.Payments)
               .HasForeignKey(x => x.OrderId);
    }
}
