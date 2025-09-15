using TheBeef.Interfaces;
using TheBeef.Enums;
namespace TheBeef.pricing;

public sealed class PricingStrategyProvider : IPricingStrategyProvider
{
    public IPricingStrategy GetFor(MembershipType membership)
        => new PercentageDiscountStrategy(membership.GetDiscountRate());
}