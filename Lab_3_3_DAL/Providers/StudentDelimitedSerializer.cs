using System;
using Lab_3_3_DAL.Entities;

namespace Lab_3_3_DAL.Providers;

public sealed class StudentDelimitedSerializer : IDelimitedSerializer<StudentEntity>
{
    private const char Separator = ';';

    public string Serialize(StudentEntity entity)
    {
        string[] parts =
        {
            entity.LastName,
            entity.FirstName,
            entity.Course.ToString(),
            entity.StudentCardNumber,
            ((int)entity.Gender).ToString(),
            entity.AverageGrade.ToString(System.Globalization.CultureInfo.InvariantCulture),
            entity.GradeBookNumber,
            entity.Doctor?.FullName ?? string.Empty,
            entity.Doctor?.Speciality ?? string.Empty,
            entity.Doctor?.Clinic ?? string.Empty,
            entity.Mechanic?.FullName ?? string.Empty,
            entity.Mechanic?.Workshop ?? string.Empty,
            entity.Mechanic?.FavoriteSkill ?? string.Empty
        };

        return string.Join(Separator, parts);
    }

    public StudentEntity Deserialize(string line)
    {
        var parts = line.Split(Separator);
        if (parts.Length < 13)
        {
            throw new FormatException("Неправильний формат рядка студента.");
        }

        var student = new StudentEntity
        {
            LastName = parts[0],
            FirstName = parts[1],
            Course = int.Parse(parts[2]),
            StudentCardNumber = parts[3],
            Gender = (Gender)Enum.Parse(typeof(Gender), parts[4]),
            AverageGrade = double.Parse(parts[5], System.Globalization.CultureInfo.InvariantCulture),
            GradeBookNumber = parts[6]
        };

        if (!string.IsNullOrWhiteSpace(parts[7]))
        {
            student.Doctor = new DoctorInfo
            {
                FullName = parts[7],
                Speciality = parts[8],
                Clinic = parts[9]
            };
        }

        if (!string.IsNullOrWhiteSpace(parts[10]))
        {
            student.Mechanic = new MechanicInfo
            {
                FullName = parts[10],
                Workshop = parts[11],
                FavoriteSkill = parts[12]
            };
        }

        return student;
    }
}

