using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Lab_3_3_BLL.Exceptions;
using Lab_3_3_BLL.Models;
using Lab_3_3_BLL.Services;
using Lab_3_3_DAL;
using Lab_3_3_DAL.Contexts;

namespace Lab_3_3_PL.UI;

internal sealed class Menu
{
    private readonly StudentService _service = new(new StudentContext());

    public void MainMenu()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ShowStudents();
                        break;
                    case "2":
                        AddStudent();
                        break;
                    case "3":
                        RemoveStudent();
                        break;
                    case "4":
                        CountExcellentStudents();
                        break;
                    case "5":
                        SaveStudents();
                        break;
                    case "6":
                        LoadStudents();
                        break;
                    case "7":
                        SeedStudents();
                        break;
                    case "8":
                        InventStory();
                        break;
                    case "9":
                        _service.Clear();
                        Console.WriteLine("Список очищено.");
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Невірний пункт меню.");
                        break;
                }
            }
            catch (StudentValidationException ex)
            {
                Console.WriteLine($"Помилка валідації: {ex.Message}");
            }
            catch (StudentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (StorageException ex)
            {
                Console.WriteLine($"Помилка доступу до файлу: {ex.Message}");
                Console.WriteLine($"Деталі: {ex.InnerException?.Message}");
            }

            if (!exit)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
                Console.ReadKey(true);
                Console.Clear();
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== Меню роботи зі студентами ===");
        Console.WriteLine("1. Показати всіх студентів");
        Console.WriteLine("2. Додати студента");
        Console.WriteLine("3. Видалити студента");
        Console.WriteLine("4. Підрахувати відмінників (чоловіки, 2 курс)");
        Console.WriteLine("5. Зберегти до файлу");
        Console.WriteLine("6. Завантажити з файлу");
        Console.WriteLine("7. Додати демо-дані");
        Console.WriteLine("8. Вигадати історію про студента");
        Console.WriteLine("9. Очистити список");
        Console.WriteLine("0. Вихід");
        Console.WriteLine();
    }

    private void ShowStudents()
    {
        if (!_service.Students.Any())
        {
            Console.WriteLine("Поки що немає жодного студента.");
            return;
        }

        int index = 1;
        foreach (var student in _service.Students)
        {
            Console.WriteLine($"{index++}. {student}");
        }
    }

    private void AddStudent()
    {
        var student = PromptStudent();
        _service.AddStudent(student);
        Console.WriteLine("Студента додано.");
    }

    private void RemoveStudent()
    {
        Console.Write("Введіть номер студентського квитка для видалення: ");
        string? number = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(number))
        {
            Console.WriteLine("Номер не може бути порожнім.");
            return;
        }

        _service.RemoveStudent(number.Trim());
        Console.WriteLine("Студента видалено.");
    }

    private void CountExcellentStudents()
    {
        int count = _service.CountExcellentSecondCourseMales();
        Console.WriteLine($"Відмінників-чоловіків 2-го курсу: {count}");
    }

    private void SaveStudents()
    {
        var settings = PromptSerializationSettings();
        _service.Save(settings.Format, settings.Path);
        Console.WriteLine($"Збережено до файлу {settings.Path}");
    }

    private void LoadStudents()
    {
        var settings = PromptSerializationSettings();
        _service.Load(settings.Format, settings.Path);
        Console.WriteLine("Дані завантажено.");
    }

    private void SeedStudents()
    {
        var demo = _service.GenerateSampleData().ToList();
        foreach (var student in demo)
        {
            try
            {
                _service.AddStudent(student);
            }
            catch (StudentValidationException)
            {
             
            }
        }

        Console.WriteLine("Додано демо-дані.");
    }

    private void InventStory()
    {
        if (!_service.Students.Any())
        {
            Console.WriteLine("Немає студентів для історій.");
            return;
        }

        ShowStudents();
        Console.Write("Оберіть номер студента: ");
        if (!int.TryParse(Console.ReadLine(), out int index))
        {
            Console.WriteLine("Невірне число.");
            return;
        }

        if (index < 1 || index > _service.Students.Count)
        {
            Console.WriteLine("Немає студента з таким номером.");
            return;
        }

        var student = _service.Students[index - 1];
        string story = _service.InventStory(student);
        Console.WriteLine();
        Console.WriteLine(story);
    }

    private StudentModel PromptStudent()
    {
        Console.Write("Прізвище: ");
        string lastName = Console.ReadLine() ?? string.Empty;

        Console.Write("Ім'я: ");
        string firstName = Console.ReadLine() ?? string.Empty;

        int course = ReadInt("Курс (1-6): ", 1, 6);

        Console.Write("Номер студентського квитка: ");
        string card = Console.ReadLine() ?? string.Empty;

        GenderType gender = ReadGender();

        double grade = ReadDouble("Середній бал (0-100): ", 0, 100);

        Console.Write("Номер залікової книжки: ");
        string gradeBook = Console.ReadLine() ?? string.Empty;

        DoctorModel? doctor = null;
        if (AskYesNo("Додати інформацію про лікаря? (y/n): "))
        {
            doctor = new DoctorModel
            {
                FullName = ReadRequired("ПІБ лікаря: "),
                Speciality = ReadRequired("Спеціальність: "),
                Clinic = ReadRequired("Клініка: ")
            };
        }

        MechanicModel? mechanic = null;
        if (AskYesNo("Додати інформацію про механіка? (y/n): "))
        {
            mechanic = new MechanicModel
            {
                FullName = ReadRequired("ПІБ механіка: "),
                Workshop = ReadRequired("Майстерня: "),
                FavoriteSkill = ReadRequired("Улюблена навичка: ")
            };
        }

        return new StudentModel
        {
            LastName = lastName,
            FirstName = firstName,
            Course = course,
            StudentCardNumber = card,
            Gender = gender,
            AverageGrade = grade,
            GradeBookNumber = gradeBook,
            Doctor = doctor,
            Mechanic = mechanic
        };
    }

    private SerializationSettings PromptSerializationSettings()
    {
        var options = _service.GetSerializationOptions();
        Console.WriteLine("Доступні формати серіалізації:");
        for (int i = 0; i < options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i].Title} ({options[i].DefaultExtension})");
        }

        Console.Write("Оберіть формат: ");
        if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > options.Count)
        {
            throw new StudentValidationException("Невірно обраний формат серіалізації.");
        }

        var selected = options[index - 1];

        Console.Write("Введіть шлях до файлу (без розширення, якщо хочете використати типове): ");
        string path = Console.ReadLine() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(path))
        {
            string defaultName = $"students{selected.DefaultExtension}";
            path = Path.Combine(Environment.CurrentDirectory, defaultName);
        }

        if (string.IsNullOrWhiteSpace(Path.GetExtension(path)))
        {
            path += selected.DefaultExtension;
        }

        return new SerializationSettings(selected.Format, path);
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Невірне число, спробуйте ще раз.");
        }
    }

    private static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Невірне число, спробуйте ще раз.");
        }
    }

    private static GenderType ReadGender()
    {
        Console.WriteLine("Стать: 1 - чоловік, 2 - жінка, інше - невідомо");
        Console.Write("Ваш вибір: ");
        string? value = Console.ReadLine();
        return value switch
        {
            "1" => GenderType.Male,
            "2" => GenderType.Female,
            _ => GenderType.Unknown
        };
    }

    private static bool AskYesNo(string prompt)
    {
        Console.Write(prompt);
        string? answer = Console.ReadLine();
        return !string.IsNullOrWhiteSpace(answer) &&
               answer.Trim().StartsWith("y", StringComparison.OrdinalIgnoreCase);
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Поле не може бути порожнім.");
        }
    }

    private sealed record SerializationSettings(SerializationFormat Format, string Path);
}

