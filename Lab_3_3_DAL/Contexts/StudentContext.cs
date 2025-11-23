using System.Collections.Generic;
using Lab_3_3_DAL.Entities;
using Lab_3_3_DAL.Providers;

namespace Lab_3_3_DAL.Contexts;

public sealed class StudentContext : EntityContext<StudentEntity>
{
    public StudentContext()
        : base(CreateProviders())
    {
    }

    private static IReadOnlyDictionary<SerializationFormat, IDataProvider<StudentEntity>> CreateProviders()
    {
        return new Dictionary<SerializationFormat, IDataProvider<StudentEntity>>
        {
            { SerializationFormat.Binary, new BinaryDataProvider<StudentEntity>() },
            { SerializationFormat.Xml, new XmlDataProvider<StudentEntity>() },
            { SerializationFormat.Json, new JsonDataProvider<StudentEntity>() },
            { SerializationFormat.Custom, new DelimitedTextProvider<StudentEntity>(new StudentDelimitedSerializer()) }
        };
    }
}

