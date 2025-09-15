using TheBeef.entities;
namespace TheBeef.Repository;

public interface ITableRepository
{
    Table GetById(string id);
    IEnumerable<Table> GetAll();
    void Save(Table table);
}