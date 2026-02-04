using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Infrastructure.Configurations;

public class ConversationConfiguration
    : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversation");

        // ===== PK =====
        builder.HasKey(x => x.Id);

        // ===== FIELDS =====
        builder.Property(x => x.Status)
               .IsRequired()
               .HasConversion<int>();

        builder.Property(x => x.CreatedAt)
               .IsRequired()
               .HasColumnType("timestamp with time zone");

        builder.Property(x => x.AssignedAt)
               .HasColumnType("timestamp with time zone");

        builder.Property(x => x.ClosedAt)
               .HasColumnType("timestamp with time zone");

        // ===== RELATIONSHIPS =====
        builder.HasOne(x => x.Customer)
               .WithMany()
               .HasForeignKey(x => x.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.AssignedStaff)
               .WithMany()
               .HasForeignKey(x => x.AssignedStaffId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Messages)
               .WithOne(x => x.Conversation)
               .HasForeignKey(x => x.ConversationId)
               .OnDelete(DeleteBehavior.Cascade);

        // ===== INDEX =====
        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.AssignedStaffId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => new { x.CustomerId, x.Status });
    }
}
