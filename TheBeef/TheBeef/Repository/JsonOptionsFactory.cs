using System.Text.Json;
using System.Text.Json.Serialization;
namespace TheBeef.Repository;

public static class JsonOptionsFactory
{
    public static JsonSerializerOptions CamelCaseIndented() => new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };
}