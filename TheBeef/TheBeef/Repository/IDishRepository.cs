using TheBeef.entities;

namespace TheBeef.Repository;

public interface IDishRepository
{
    Dish GetByName(string name);
}