namespace TheBeef.Repository;

public abstract class JsonRepositoryBase<T, TKey> where TKey : notnull
{
    private readonly JsonFileStore<T, TKey> _store;
    private readonly Func<T, TKey> _key;

    protected JsonRepositoryBase(string path, Func<T, TKey> keySelector)
    {
        _store = new JsonFileStore<T, TKey>(path, keySelector);
        _key = keySelector;
    }

    protected void Upsert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var all = _store.ReadAll();
        all[_key(entity)] = entity;
        _store.WriteAll(all);
    }

    protected T GetCore(TKey id)
    {
        var all = _store.ReadAll();
        if (all.TryGetValue(id, out var entity)) return entity!;
        throw new KeyNotFoundException($"Entity {id} not found.");
    }
    protected IEnumerable<T> ReadAllValues()
    {
        return _store.ReadAll().Values; 
    }
}