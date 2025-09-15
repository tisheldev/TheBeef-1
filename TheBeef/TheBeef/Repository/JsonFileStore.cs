using System.Text.Json;

namespace TheBeef.Repository;

public sealed class JsonFileStore<T, TKey>
{
    private readonly string _path;
    private readonly Func<T, TKey> _keySelector;
    private readonly JsonSerializerOptions _options = JsonOptionsFactory.CamelCaseIndented();
    private readonly object _lock = new();

    public JsonFileStore(string path, Func<T, TKey> keySelector)
    {
        _path = path ?? throw new ArgumentNullException(nameof(path));
        _keySelector = keySelector ?? throw new ArgumentNullException(nameof(keySelector));
        FileUtils.EnsureFileExists(_path, "[]");
    }

    public Dictionary<TKey, T> ReadAll()
    {
        lock (_lock)
        {
            var json = File.ReadAllText(_path);
            var list = JsonSerializer.Deserialize<List<T>>(json, _options) ?? new();
            return list.ToDictionary(_keySelector);
        }
    }

    public void WriteAll(Dictionary<TKey, T> data)
    {
        lock (_lock)
        {
            FileAtomic.WriteJsonAtomic(_path, data.Values.ToList(), _options);
        }
    }
}