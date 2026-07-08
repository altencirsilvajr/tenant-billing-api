namespace TenantBilling.Domain.Audit;

public sealed class AuditLogEntry
{
    private AuditLogEntry()
    {
    }

    public long Id { get; private set; }

    public Guid? TenantId { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public string EntityType { get; private set; } = string.Empty;

    public string EntityId { get; private set; } = string.Empty;

    public string Actor { get; private set; } = string.Empty;

    public string PayloadJson { get; private set; } = string.Empty;

    public DateTimeOffset OccurredUtc { get; private set; }

    public static AuditLogEntry Append(
        Guid? tenantId,
        string eventType,
        string entityType,
        string entityId,
        string actor,
        string payloadJson,
        DateTimeOffset occurredUtc)
    {
        return new AuditLogEntry
        {
            TenantId = tenantId,
            EventType = Required(eventType, nameof(eventType)),
            EntityType = Required(entityType, nameof(entityType)),
            EntityId = Required(entityId, nameof(entityId)),
            Actor = Required(actor, nameof(actor)),
            PayloadJson = Required(payloadJson, nameof(payloadJson)),
            OccurredUtc = occurredUtc
        };
    }

    private static string Required(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", paramName);
        }

        return value.Trim();
    }
}
