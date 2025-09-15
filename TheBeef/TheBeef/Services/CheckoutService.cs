using TheBeef.entities;
using TheBeef.Interfaces;

namespace TheBeef.Services;

public sealed class CheckoutService
{
    private readonly IOrderService _ordersvc;
    private readonly IPaymentService _payments;

    public CheckoutService(IOrderService orderService, IPaymentService payments)
    {
        _ordersvc = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
    }

    public Order placeOrder(User user, Table table, List<Dish> dishes)
    {
        var order = _ordersvc.Build(user, table, dishes);
        _ordersvc.Price(order);
        _payments.Charge(user.Id, order.totalPrice);
        order.isPaid = true;
        _ordersvc.Save(order);
        return order;
    }
}