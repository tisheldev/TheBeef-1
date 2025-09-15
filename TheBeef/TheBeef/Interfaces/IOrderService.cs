using TheBeef.entities;
namespace TheBeef.Interfaces;

public interface IOrderService
{
    Order Build(User user, Table table, List<Dish> dishes); 
    int Price(Order order);                                
    void Save(Order order);                            
}