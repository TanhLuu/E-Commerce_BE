using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Infrastructure.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("cart");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.CustomerId).IsUnique();

        builder.Property(x => x.CreatedAt)
               .HasColumnType("timestamp with time zone");

        builder.Property(x => x.UpdatedAt)
               .HasColumnType("timestamp with time zone");

        builder.HasOne(x => x.Customer)
               .WithOne(x => x.Cart)
               .HasForeignKey<Cart>(x => x.CustomerId);
    }
}
