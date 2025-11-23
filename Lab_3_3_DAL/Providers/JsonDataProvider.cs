using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Lab_3_3_DAL.Providers;

public sealed class JsonDataProvider<T> : IDataProvider<T>
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public string DefaultExtension => ".json";

    public void Serialize(IEnumerable<T> entities, string filePath)
    {
        var list = entities.ToList();
        string json = JsonSerializer.Serialize(list, _options);
        File.WriteAllText(filePath, json, Encoding.UTF8);
    }

    public IReadOnlyList<T> Deserialize(string filePath)
    {
        if (!File.Exists(filePath))
            return new List<T>();

        string json = File.ReadAllText(filePath, Encoding.UTF8);
        var result = JsonSerializer.Deserialize<List<T>>(json, _options);
        return result ?? new List<T>();
    }
}

