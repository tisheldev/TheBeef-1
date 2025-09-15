using TheBeef.entities;
using TheBeef.Interfaces;
using TheBeef.pricing;
namespace TheBeef.Factory;

public class OrderFactory : IOrderFactory
{
    private readonly IOrderIdGenerator _ids;
    public OrderFactory(IOrderIdGenerator ids) => _ids = ids ?? throw new ArgumentNullException(nameof(ids));

    public Order CreateOrder(User user, Table table, List<Dish> dishes)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(dishes);
        if (dishes.Any(d => d is null))
            throw new ArgumentException("Dishes list contains null item.", nameof(dishes));

        return new Order
        {
            Id = _ids.NewId(),
            userId = user.Id,
            tableId = table.Id,
            Dishes = dishes,
            MembershipAtOrder = user.Membership, 
            isPaid = false,
            totalPrice = 0
        };
    }
}