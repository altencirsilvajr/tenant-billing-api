namespace TenantBilling.Domain.Billing;

public sealed record Money
{
    public decimal Amount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public static Money Create(decimal amount, string currency)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        var normalizedCurrency = NormalizeCurrency(currency);

        return new Money
        {
            Amount = decimal.Round(amount, 2, MidpointRounding.ToEven),
            Currency = normalizedCurrency
        };
    }

    private static string NormalizeCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency is required.", nameof(currency));
        }

        var normalized = currency.Trim().ToUpperInvariant();

        if (normalized.Length != 3 || normalized.Any(character => !char.IsLetter(character)))
        {
            throw new ArgumentException("Currency must be a 3-letter ISO code.", nameof(currency));
        }

        return normalized;
    }
}
