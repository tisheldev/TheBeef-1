using TheBeef.entities;
using TheBeef.Interfaces;
using TheBeef.Repository;

namespace TheBeef.Services;

public class OrderService : IOrderService
{
    private readonly IPricingStrategyProvider _pricing;
    private readonly IOrderRepository _orders;
    private readonly IOrderFactory _factory;

    public OrderService(IPricingStrategyProvider pricing, IOrderRepository orders, IOrderFactory factory)
    {
        _pricing = pricing;
        _orders = orders;
        _factory = factory;
    }

    public Order Build(User user, Table table, List<Dish> dishes)
        => _factory.CreateOrder(user, table, dishes);

    public int Price(Order order)
    {
        var strategy = _pricing.GetFor(order.MembershipAtOrder);
        var total = (int)strategy.CalculateTotal(order.Dishes.Select(d => (decimal)d.Price));
        order.totalPrice = total;
        return total;
    }

    public void Save(Order order) => _orders.Save(order);
}