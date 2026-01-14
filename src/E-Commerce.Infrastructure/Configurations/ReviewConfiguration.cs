using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Infrastructure.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("review");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.OrderItemId).IsUnique();

        builder.HasOne(x => x.Customer)
               .WithMany(x => x.Reviews)
               .HasForeignKey(x => x.CustomerId);

        builder.HasOne(x => x.Product)
               .WithMany()
               .HasForeignKey(x => x.ProductId);

        builder.HasOne(x => x.OrderItem)
               .WithOne()
               .HasForeignKey<Review>(x => x.OrderItemId);
    }
}
