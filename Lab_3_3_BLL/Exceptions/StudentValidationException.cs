using System;

namespace Lab_3_3_BLL.Exceptions;

public class StudentValidationException : Exception
{
    public StudentValidationException(string message) : base(message)
    {
    }
}

