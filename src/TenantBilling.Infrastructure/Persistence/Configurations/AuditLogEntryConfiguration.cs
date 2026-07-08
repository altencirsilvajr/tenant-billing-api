using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantBilling.Domain.Audit;

namespace TenantBilling.Infrastructure.Persistence.Configurations;

public sealed class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.ToTable("audit_log_entries");

        builder.HasKey(entry => entry.Id);

        builder.Property(entry => entry.Id)
            .ValueGeneratedOnAdd();

        builder.Property(entry => entry.EventType)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(entry => entry.EntityType)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(entry => entry.EntityId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(entry => entry.Actor)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(entry => entry.PayloadJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(entry => entry.OccurredUtc)
            .IsRequired();

        builder.HasIndex(entry => new { entry.TenantId, entry.OccurredUtc });
    }
}
