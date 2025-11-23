using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab_3_3_DAL.Providers;

public sealed class DelimitedTextProvider<T> : IDataProvider<T>
{
    private readonly IDelimitedSerializer<T> _serializer;

    public DelimitedTextProvider(IDelimitedSerializer<T> serializer)
    {
        _serializer = serializer;
    }

    public string DefaultExtension => ".txt";

    public void Serialize(IEnumerable<T> entities, string filePath)
    {
        using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
        foreach (var entity in entities)
        {
            writer.WriteLine(_serializer.Serialize(entity));
        }
    }

    public IReadOnlyList<T> Deserialize(string filePath)
    {
        if (!File.Exists(filePath))
            return new List<T>();

        var result = new List<T>();
        foreach (var line in File.ReadLines(filePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            result.Add(_serializer.Deserialize(line));
        }

        return result;
    }
}

