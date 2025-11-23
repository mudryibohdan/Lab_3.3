using System;

namespace Lab_3_3_BLL.Exceptions;

public class StudentNotFoundException : Exception
{
    public StudentNotFoundException(string studentCard)
        : base($"Студента зі студентським квитком \"{studentCard}\" не знайдено.")
    {
    }
}

