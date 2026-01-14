using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Infrastructure.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("product_image");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ImageUrl)
               .IsRequired();

        builder.Property(x => x.IsPrimary)
               .IsRequired();

        builder.HasOne(x => x.Product)
               .WithMany(x => x.Images)
               .HasForeignKey(x => x.ProductId);
    }
}
