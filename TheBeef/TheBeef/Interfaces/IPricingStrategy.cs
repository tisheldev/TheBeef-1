namespace TheBeef.Interfaces;
using TheBeef.entities;
public interface IPricingStrategy
{
    decimal CalculateTotal(IEnumerable<decimal> dishPrices);
}