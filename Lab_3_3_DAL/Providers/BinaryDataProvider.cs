using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;

namespace Lab_3_3_DAL.Providers;

public sealed class BinaryDataProvider<T> : IDataProvider<T>
{
    public string DefaultExtension => ".dat";

    public void Serialize(IEnumerable<T> entities, string filePath)
    {
        var list = entities.ToList();
        var serializer = new DataContractSerializer(typeof(List<T>));
        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        serializer.WriteObject(fs, list);
    }

    public IReadOnlyList<T> Deserialize(string filePath)
    {
        if (!File.Exists(filePath))
            return new List<T>();

        var serializer = new DataContractSerializer(typeof(List<T>));
        using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        if (serializer.ReadObject(fs) is List<T> list)
        {
            return list;
        }

        return new List<T>();
    }
}

