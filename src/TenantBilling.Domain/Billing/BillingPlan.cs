namespace TenantBilling.Domain.Billing;

public sealed class BillingPlan
{
    private BillingPlan()
    {
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public Money MonthlyPrice { get; private set; } = default!;

    public DateTimeOffset CreatedUtc { get; private set; }

    public static BillingPlan Create(
        string code,
        string name,
        Money monthlyPrice,
        DateTimeOffset createdUtc)
    {
        return new BillingPlan
        {
            Id = Guid.NewGuid(),
            Code = NormalizeCode(code),
            Name = Required(name, nameof(name)),
            MonthlyPrice = monthlyPrice,
            CreatedUtc = createdUtc
        };
    }

    private static string NormalizeCode(string code)
    {
        var normalized = Required(code, nameof(code)).ToUpperInvariant();

        if (normalized.Any(character => !char.IsLetterOrDigit(character) && character is not '-' and not '_'))
        {
            throw new ArgumentException("Plan code must contain only letters, digits, '-' or '_'.", nameof(code));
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
