using TheBeef.entities;

namespace TheBeef.Repository;

public sealed class JsonTableRepository: 
    JsonRepositoryBase<Table, string>, ITableRepository
{ 
    private static string DefaultPath =>
        Path.Combine(AppContext.BaseDirectory, "data", "Table.json");
    public JsonTableRepository() : base(DefaultPath, t => t.Id) { }
    public JsonTableRepository(string tablePath) : base(tablePath, T => T.Id) {}
    public void Save(Table table) => Upsert(table);
    public Table GetById(string id) => GetCore(id);
    public IEnumerable<Table> GetAll() => ReadAllValues().ToList();  
}