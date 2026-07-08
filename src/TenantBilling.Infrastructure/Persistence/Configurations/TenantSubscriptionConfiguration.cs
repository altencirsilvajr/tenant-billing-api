using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantBilling.Domain.Billing;

namespace TenantBilling.Infrastructure.Persistence.Configurations;

public sealed class TenantSubscriptionConfiguration : IEntityTypeConfiguration<TenantSubscription>
{
    public void Configure(EntityTypeBuilder<TenantSubscription> builder)
    {
        builder.ToTable("tenant_subscriptions");

        builder.HasKey(subscription => subscription.Id);

        builder.Property(subscription => subscription.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(subscription => subscription.StartedUtc)
            .IsRequired();

        builder.Property(subscription => subscription.RenewsUtc)
            .IsRequired();

        builder.HasIndex(subscription => subscription.TenantId)
            .IsUnique();

        builder.OwnsOne(
            subscription => subscription.PlanSnapshot,
            snapshot =>
            {
                snapshot.Property(plan => plan.BillingPlanId)
                    .HasColumnName("billing_plan_id")
                    .IsRequired();

                snapshot.Property(plan => plan.PlanCode)
                    .HasColumnName("plan_code")
                    .HasMaxLength(64)
                    .IsRequired();

                snapshot.Property(plan => plan.PlanName)
                    .HasColumnName("plan_name")
                    .HasMaxLength(120)
                    .IsRequired();

                snapshot.OwnsOne(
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
            });
    }
}
