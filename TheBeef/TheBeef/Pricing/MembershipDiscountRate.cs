using TheBeef.Enums;
namespace TheBeef.pricing;

public static class MembershipDiscountRate
{
    public static decimal GetDiscountRate(this MembershipType type) =>
        type switch
        {
            MembershipType.Regular => 1.0m,
            MembershipType.Premium => 0.9m,
            _ => 1.0m
        };
}