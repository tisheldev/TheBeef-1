using TheBeef.entities;
using TheBeef.Interfaces;

namespace TheBeef.Repository;

public sealed class JsonOrderRepository
    : JsonRepositoryBase<Order, string>, IOrderRepository
{
    private static string DefaultPath =>
        Path.Combine(AppContext.BaseDirectory, "data", "orders.json");
    public JsonOrderRepository() : base(DefaultPath, o => o.Id) { }

    public JsonOrderRepository(string path) : base(path, o => o.Id) { }
    public void Save(Order order) => Upsert(order);
    public Order GetById(string id) => GetCore(id);
}
