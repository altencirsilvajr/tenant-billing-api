namespace TenantBilling.Domain.Tenancy;

public sealed class Tenant
{
    private Tenant()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public DateTimeOffset CreatedUtc { get; private set; }

    public static Tenant Create(string name, string slug, DateTimeOffset createdUtc)
    {
        return new Tenant
        {
            Id = Guid.NewGuid(),
            Name = Required(name, nameof(name)),
            Slug = NormalizeSlug(slug),
            CreatedUtc = createdUtc
        };
    }

    private static string NormalizeSlug(string slug)
    {
        var normalized = Required(slug, nameof(slug)).ToLowerInvariant();

        if (normalized.Any(character => !char.IsLetterOrDigit(character) && character != '-'))
        {
            throw new ArgumentException("Slug must contain only lowercase letters, digits or '-'.", nameof(slug));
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
