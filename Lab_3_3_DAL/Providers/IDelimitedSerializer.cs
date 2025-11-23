namespace Lab_3_3_DAL.Providers;

public interface IDelimitedSerializer<T>
{
    string Serialize(T entity);
    T Deserialize(string line);
}

