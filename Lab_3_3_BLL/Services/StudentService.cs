using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lab_3_3_BLL.Exceptions;
using Lab_3_3_BLL.Mappers;
using Lab_3_3_BLL.Models;
using Lab_3_3_DAL;
using Lab_3_3_DAL.Contexts;
using Lab_3_3_DAL.Entities;

namespace Lab_3_3_BLL.Services;

public sealed class StudentService
{
    private readonly StudentContext _context;
    private readonly List<StudentModel> _students = new();

    private const double ExcellentThreshold = 90.0;

    public StudentService(StudentContext context)
    {
        _context = context;
    }

    public IReadOnlyList<StudentModel> Students => _students.AsReadOnly();

    public IReadOnlyList<SerializationDescriptor> GetSerializationOptions()
    {
        return Enum.GetValues<SerializationFormat>()
            .Select(format =>
                new SerializationDescriptor(format, format.ToString(), _context.GetDefaultExtension(format)))
            .ToList();
    }

    public void AddStudent(StudentModel student)
    {
        Validate(student);

        if (_students.Any(s =>
                s.StudentCardNumber.Equals(student.StudentCardNumber, StringComparison.OrdinalIgnoreCase)))
        {
            throw new StudentValidationException("Студент з таким студентським квитком уже існує.");
        }

        _students.Add(student);
    }

    public void RemoveStudent(string studentCardNumber)
    {
        int removed = _students.RemoveAll(s =>
            s.StudentCardNumber.Equals(studentCardNumber, StringComparison.OrdinalIgnoreCase));

        if (removed == 0)
        {
            throw new StudentNotFoundException(studentCardNumber);
        }
    }

    public int CountExcellentSecondCourseMales()
    {
        return _students.Count(s =>
            s.Gender == GenderType.Male &&
            s.Course == 2 &&
            s.AverageGrade >= ExcellentThreshold);
    }

    public void Clear() => _students.Clear();

    public void ReplaceAll(IEnumerable<StudentModel> students)
    {
        _students.Clear();
        foreach (var student in students)
        {
            AddStudentWithoutUniquenessCheck(student);
        }
    }

    public void Save(SerializationFormat format, string filePath)
    {
        try
        {
            var entities = _students.Select(StudentMapper.ToEntity).ToList();
            _context.SaveAll(entities, format, filePath);
        }
        catch (IOException ex)
        {
            throw new StorageException("Не вдалося зберегти файл.", ex);
        }
    }

    public void Load(SerializationFormat format, string filePath)
    {
        try
        {
            var entities = _context.LoadAll(format, filePath);
            var models = entities.Select(StudentMapper.FromEntity).ToList();
            _students.Clear();

            foreach (var model in models)
            {
                AddStudentWithoutUniquenessCheck(model);
            }
        }
        catch (Exception ex) when (ex is IOException || ex is FormatException)
        {
            throw new StorageException("Не вдалося прочитати файл із даними студентів.", ex);
        }
    }

    public IEnumerable<StudentModel> GenerateSampleData()
    {
        var sample = new[]
        {
            new StudentModel
            {
                LastName = "Коваленко",
                FirstName = "Ілля",
                Course = 2,
                StudentCardNumber = "AB12345",
                Gender = GenderType.Male,
                AverageGrade = 95,
                GradeBookNumber = "ZK-1001",
                Doctor = new DoctorModel
                {
                    FullName = "д-р Анна Лисенко",
                    Speciality = "Терапевт",
                    Clinic = "НАУ"
                },
                Mechanic = new MechanicModel
                {
                    FullName = "Петро Механік",
                    Workshop = "STEM Lab",
                    FavoriteSkill = "вигадувати історії"
                }
            },
            new StudentModel
            {
                LastName = "Мельник",
                FirstName = "Олена",
                Course = 1,
                StudentCardNumber = "AB22345",
                Gender = GenderType.Female,
                AverageGrade = 88,
                GradeBookNumber = "ZK-1002"
            },
            new StudentModel
            {
                LastName = "Демчук",
                FirstName = "Андрій",
                Course = 2,
                StudentCardNumber = "AB32345",
                Gender = GenderType.Male,
                AverageGrade = 91,
                GradeBookNumber = "ZK-1003"
            }
        };

        return sample;
    }

    public string InventStory(StudentModel student)
    {
        return $"{student.FirstName} {student.LastName} вчиться на {student.Course}-му курсі " +
               $"і мріє вигадувати історії разом із {student.Mechanic?.FullName ?? "таємним механіком"}. " +
               $"Його лікар {student.Doctor?.FullName ?? "невідомий"} підтримує середній бал {student.AverageGrade:F1}.";
    }

    private void Validate(StudentModel student)
    {
        if (string.IsNullOrWhiteSpace(student.LastName) || string.IsNullOrWhiteSpace(student.FirstName))
        {
            throw new StudentValidationException("Ім'я та прізвище не можуть бути порожніми.");
        }

        if (student.Course < 1 || student.Course > 6)
        {
            throw new StudentValidationException("Курс повинен бути в діапазоні 1-6.");
        }

        if (string.IsNullOrWhiteSpace(student.StudentCardNumber))
        {
            throw new StudentValidationException("Необхідно вказати номер студентського квитка.");
        }

        if (student.AverageGrade < 0 || student.AverageGrade > 100)
        {
            throw new StudentValidationException("Середній бал повинен бути в межах 0-100.");
        }

        if (string.IsNullOrWhiteSpace(student.GradeBookNumber))
        {
            throw new StudentValidationException("Необхідно вказати номер залікової книжки.");
        }
    }

    private void AddStudentWithoutUniquenessCheck(StudentModel model)
    {
        Validate(model);
        _students.Add(model);
    }
}

