namespace TheBeef.Repository;

public static class FileUtils
{
    public static void EnsureFileExists(string path, string initialContent = "[]")
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        if (!File.Exists(path))
            File.WriteAllText(path, initialContent);
    }
}