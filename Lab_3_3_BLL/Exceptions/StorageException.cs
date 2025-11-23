using System;

namespace Lab_3_3_BLL.Exceptions;

public class StorageException : Exception
{
    public StorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

