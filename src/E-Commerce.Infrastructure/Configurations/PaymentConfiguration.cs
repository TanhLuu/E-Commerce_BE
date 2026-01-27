using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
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

        builder.Property(x => x.Currency)
               .HasMaxLength(10)
               .IsRequired();

        // ENUM → STRING
        builder.Property(x => x.Method)
               .HasConversion<string>()
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(x => x.Status)
               .HasConversion<string>()
               .HasMaxLength(50)
               .IsRequired();

        // 🔥 PAYOS
        builder.Property(x => x.PaymentLinkId)
               .HasMaxLength(255);

        builder.Property(x => x.CheckoutUrl)
               .HasMaxLength(500);

        builder.Property(x => x.QrCode)
               .HasColumnType("text");

        builder.Property(x => x.ProviderTransactionId)
               .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
               .HasColumnType("timestamp with time zone");

        builder.Property(x => x.PaidAt)
               .HasColumnType("timestamp with time zone");

        builder.HasOne(x => x.Order)
               .WithMany(o => o.Payments)
               .HasForeignKey(x => x.OrderId);

        builder.Property(x => x.OrderCode)
                .IsRequired();

        builder.HasIndex(x => x.OrderCode)
               .IsUnique();

    }

}
