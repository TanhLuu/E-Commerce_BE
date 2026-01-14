using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Infrastructure.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("message");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SenderRole)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.IsRead)
               .IsRequired();

        builder.Property(x => x.CreatedAt)
               .HasColumnType("timestamp with time zone");

        builder.HasOne(x => x.Customer)
               .WithMany(x => x.Messages)
               .HasForeignKey(x => x.CustomerId);
    }
}
