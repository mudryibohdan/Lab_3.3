using System.Collections.Generic;

namespace Lab_3_3_DAL.Providers;

public interface IDataProvider<T>
{
    void Serialize(IEnumerable<T> entities, string filePath);
    IReadOnlyList<T> Deserialize(string filePath);
    string DefaultExtension { get; }
}

