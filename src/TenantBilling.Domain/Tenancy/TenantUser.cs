using TenantBilling.Domain.Abstractions;

namespace TenantBilling.Domain.Tenancy;

public sealed class TenantUser : ITenantOwned
{
    private TenantUser()
    {
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public TenantUserRole Role { get; private set; }

    public DateTimeOffset CreatedUtc { get; private set; }

    public static TenantUser Create(
        Guid tenantId,
        string email,
        string displayName,
        TenantUserRole role,
        DateTimeOffset createdUtc)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant id is required.", nameof(tenantId));
        }

        return new TenantUser
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Email = NormalizeEmail(email),
            DisplayName = Required(displayName, nameof(displayName)),
            Role = role,
            CreatedUtc = createdUtc
        };
    }

    private static string NormalizeEmail(string email)
    {
        var normalized = Required(email, nameof(email)).ToLowerInvariant();

        if (!normalized.Contains('@'))
        {
            throw new ArgumentException("Email must contain '@'.", nameof(email));
        }

        return normalized;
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
