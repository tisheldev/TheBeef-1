using TheBeef.Interfaces;
namespace TheBeef.pricing;

public sealed class PercentageDiscountStrategy : IPricingStrategy
{
    private readonly decimal _rate;
    public PercentageDiscountStrategy(decimal rate) => _rate = rate;

    public decimal CalculateTotal(IEnumerable<decimal> dishPrices)
        => dishPrices.Sum() * _rate;
}