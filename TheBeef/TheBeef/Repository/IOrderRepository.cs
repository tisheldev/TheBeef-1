namespace TheBeef.Repository;
using TheBeef.entities;

public interface IOrderRepository
{
    public void Save(Order order);
    public Order GetById(string id);
}