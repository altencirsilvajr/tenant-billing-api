using TenantBilling.Domain.Audit;

namespace TenantBilling.DomainTests.Audit;

public sealed class AuditLogEntryTests
{
    [Fact]
    public void Append_should_allow_platform_scoped_entries()
    {
        var occurredUtc = new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero);

        var entry = AuditLogEntry.Append(
            tenantId: null,
            eventType: "plan.created",
            entityType: "BillingPlan",
            entityId: Guid.NewGuid().ToString("N"),
            actor: "platform-admin",
            payloadJson: """{"code":"STARTER"}""",
            occurredUtc: occurredUtc);

        Assert.Null(entry.TenantId);
        Assert.Equal("plan.created", entry.EventType);
        Assert.Equal(occurredUtc, entry.OccurredUtc);
    }
}
