using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantBilling.Domain.Billing;

namespace TenantBilling.Infrastructure.Persistence.Configurations;

public sealed class BillingPlanConfiguration : IEntityTypeConfiguration<BillingPlan>
{
    public void Configure(EntityTypeBuilder<BillingPlan> builder)
    {
        builder.ToTable("billing_plans");

        builder.HasKey(plan => plan.Id);

        builder.Property(plan => plan.Code)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(plan => plan.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(plan => plan.CreatedUtc)
            .IsRequired();

        builder.HasIndex(plan => plan.Code)
            .IsUnique();

        builder.OwnsOne(
            plan => plan.MonthlyPrice,
            money =>
            {
                money.Property(price => price.Amount)
                    .HasColumnName("monthly_price_amount")
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(price => price.Currency)
                    .HasColumnName("monthly_price_currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });
    }
}
