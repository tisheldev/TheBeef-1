using TheBeef.entities;
namespace TheBeef.Interfaces;

public interface IOrderFactory
{
    Order CreateOrder(User user, Table table, List<Dish> dishes);
}