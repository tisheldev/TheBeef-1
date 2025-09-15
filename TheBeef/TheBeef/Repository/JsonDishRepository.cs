using TheBeef.entities;

namespace TheBeef.Repository;

public class JsonDishRepository: JsonRepositoryBase<Dish,string>, IDishRepository
{
    private static string DefaultPath =>
        Path.Combine(AppContext.BaseDirectory, "data", "Dish.json");
    public JsonDishRepository(string dishPath) : base(dishPath, D => D.Name) {}
    public Dish GetByName(string dishName) => GetCore(dishName);

}