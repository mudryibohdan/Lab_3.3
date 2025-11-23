using System;
using System.Collections.Generic;
using System.IO;
using Lab_3_3_DAL.Providers;

namespace Lab_3_3_DAL.Contexts;

public class EntityContext<T>
{
    private readonly IReadOnlyDictionary<SerializationFormat, IDataProvider<T>> _providers;

    protected EntityContext(IReadOnlyDictionary<SerializationFormat, IDataProvider<T>> providers)
    {
        _providers = providers;
    }

    public void SaveAll(IEnumerable<T> entities, SerializationFormat format, string filePath)
    {
        var provider = GetProvider(format);
        string preparedPath = PreparePath(filePath, provider);
        provider.Serialize(entities, preparedPath);
    }

    public IReadOnlyList<T> LoadAll(SerializationFormat format, string filePath)
    {
        var provider = GetProvider(format);
        string preparedPath = EnsureExtension(filePath, provider);
        return provider.Deserialize(preparedPath);
    }

    public bool Exists(string filePath)
    {
        return File.Exists(filePath);
    }

    public void Delete(string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public string GetDefaultExtension(SerializationFormat format)
    {
        return GetProvider(format).DefaultExtension;
    }

    private IDataProvider<T> GetProvider(SerializationFormat format)
    {
        if (!_providers.TryGetValue(format, out var provider))
        {
            throw new ArgumentOutOfRangeException(nameof(format), $"Невідомий формат {format}");
        }

        return provider;
    }

    private static string PreparePath(string filePath, IDataProvider<T> provider)
    {
        string normalized = EnsureExtension(filePath, provider);
        string? directory = Path.GetDirectoryName(normalized);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        return normalized;
    }

    private static string EnsureExtension(string filePath, IDataProvider<T> provider)
    {
        string extension = Path.GetExtension(filePath);
        if (string.IsNullOrWhiteSpace(extension))
        {
            return filePath + provider.DefaultExtension;
        }

        return filePath;
    }
}

