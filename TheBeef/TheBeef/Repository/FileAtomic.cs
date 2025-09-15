using System.Text.Json;

namespace TheBeef.Repository;

public static class FileAtomic
{
    public static void WriteAllTextAtomic(string path, string content)
    {
        var temp = path + ".tmp";
        File.WriteAllText(temp, content);
        try
        {
            File.Replace(temp, path, destinationBackupFileName: null);
        }
        catch (PlatformNotSupportedException)
        {
            if (File.Exists(path)) File.Delete(path);
            File.Move(temp, path);
        }
    }

    public static void WriteJsonAtomic<T>(string path, T data, JsonSerializerOptions? options = null)
    {
        var json = JsonSerializer.Serialize(data, options ?? JsonOptionsFactory.CamelCaseIndented());
        WriteAllTextAtomic(path, json);
    }
}