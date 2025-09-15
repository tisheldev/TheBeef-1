using TheBeef.Enums;
namespace TheBeef.Interfaces;

public interface IPricingStrategyProvider
{
    IPricingStrategy GetFor(MembershipType membership);
}