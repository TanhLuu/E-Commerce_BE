using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Infrastructure.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("review");

        // ===== PK =====
        builder.HasKey(x => x.Id);

        // ===== FIELDS =====
        builder.Property(x => x.Rating)
               .IsRequired();

        builder.Property(x => x.Comment)
               .HasColumnType("text");

        builder.Property(x => x.AdminReply)
               .HasColumnType("text");

        builder.Property(x => x.CreatedAt)
               .IsRequired()
               .HasColumnType("timestamp with time zone");

        builder.Property(x => x.RepliedAt)
               .HasColumnType("timestamp with time zone");

        // ===== CONSTRAINTS =====

        // 🔥 1 OrderItem chỉ được review 1 lần
        builder.HasIndex(x => x.OrderItemId)
               .IsUnique();

        // ===== RELATIONSHIPS =====

        // Review -> Customer (1-N)
        builder.HasOne(x => x.Customer)
               .WithMany(x => x.Reviews)
               .HasForeignKey(x => x.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Review -> Product (N-1)
        builder.HasOne(x => x.Product)
               .WithMany()
               .HasForeignKey(x => x.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        // Review -> OrderItem (1-1)
        builder.HasOne(x => x.OrderItem)
               .WithOne()
               .HasForeignKey<Review>(x => x.OrderItemId)
               .OnDelete(DeleteBehavior.Cascade);

        // ===== OPTIONAL INDEX (QUERY NHANH) =====
        builder.HasIndex(x => x.ProductId);
        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.CreatedAt);
    }
}
