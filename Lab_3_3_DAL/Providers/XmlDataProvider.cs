using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Lab_3_3_DAL.Providers;

public sealed class XmlDataProvider<T> : IDataProvider<T>
{
    public string DefaultExtension => ".xml";

    public void Serialize(IEnumerable<T> entities, string filePath)
    {
        var list = entities.ToList();
        var serializer = new XmlSerializer(typeof(List<T>));
        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        serializer.Serialize(fs, list);
    }

    public IReadOnlyList<T> Deserialize(string filePath)
    {
        if (!File.Exists(filePath))
            return new List<T>();

        var serializer = new XmlSerializer(typeof(List<T>));
        using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        if (serializer.Deserialize(fs) is List<T> list)
        {
            return list;
        }

        return new List<T>();
    }
}

