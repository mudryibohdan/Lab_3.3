using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lab_3_3;

internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Частина 1. Дослідження механізму серіалізації ===\n");
        Console.WriteLine("1. Клас Flight створено з підтримкою серіалізації\n");
        Console.WriteLine("2. Створення масиву об'єктів Flight та серіалізація:");
        Flight[] flights = CreateFlightArray();
        Console.WriteLine($"Створено масив з {flights.Length} об'єктів:");
        foreach (var flight in flights)
        {
            Console.WriteLine($"  - {flight}");
        }
        Console.WriteLine();
        Console.WriteLine("3-5. Демонстрація різних видів серіалізації:\n");
        DemonstrateBinarySerialization(flights);
        DemonstrateXmlSerialization(flights);
        DemonstrateJsonSerialization(flights);
        DemonstrateCustomSerialization(flights);

        Console.WriteLine("\n6. Відновлення об'єктів з файлів:");
        RestoreFromFiles();

        Console.WriteLine("\n7. Порівняння серіалізації масиву та колекції:");
        CompareArrayAndCollection(flights);

        Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }

    static Flight[] CreateFlightArray()
    {
        return new Flight[]
        {
            new Flight
            {
                Number = "UA101",
                Date = new DateTime(2024, 1, 15),
                DeparturePoint = "Київ",
                ArrivalPoint = "Львів",
                DepartureTime = new TimeSpan(8, 30, 0),
                ArrivalTime = new TimeSpan(11, 45, 0)
            },
            new Flight
            {
                Number = "UA202",
                Date = new DateTime(2024, 1, 16),
                DeparturePoint = "Одеса",
                ArrivalPoint = "Харків",
                DepartureTime = new TimeSpan(14, 0, 0),
                ArrivalTime = new TimeSpan(17, 30, 0)
            },
            new Flight
            {
                Number = "UA303",
                Date = new DateTime(2024, 1, 17),
                DeparturePoint = "Дніпро",
                ArrivalPoint = "Запоріжжя",
                DepartureTime = new TimeSpan(6, 15, 0),
                ArrivalTime = new TimeSpan(8, 0, 0)
            },
            new Flight
            {
                Number = "UA404",
                Date = new DateTime(2024, 1, 18),
                DeparturePoint = "Львів",
                ArrivalPoint = "Київ",
                DepartureTime = new TimeSpan(20, 0, 0),
                ArrivalTime = new TimeSpan(23, 15, 0)
            },
            new Flight
            {
                Number = "UA505",
                Date = new DateTime(2024, 1, 19),
                DeparturePoint = "Харків",
                ArrivalPoint = "Одеса",
                DepartureTime = new TimeSpan(10, 30, 0),
                ArrivalTime = new TimeSpan(14, 45, 0)
            }
        };
    }

    static void DemonstrateBinarySerialization(Flight[] flights)
    {
        Console.WriteLine("Бінарна серіалізація (DataContract):");
        string filePath = "flights.bin";

        DataContractSerializer serializer = new DataContractSerializer(typeof(Flight[]));
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        {
            serializer.WriteObject(fs, flights);
        }
        Console.WriteLine($"  ✓ Масив серіалізовано у файл: {filePath}");

        Flight[]? restored = null;
        using (FileStream fs = new FileStream(filePath, FileMode.Open))
        {
            restored = (Flight[]?)serializer.ReadObject(fs);
        }

        if (restored != null)
        {
            Console.WriteLine($"  ✓ Масив відновлено з файлу. Кількість об'єктів: {restored.Length}");
        }
        Console.WriteLine();
    }

    static void DemonstrateXmlSerialization(Flight[] flights)
    {
        Console.WriteLine("XML серіалізація:");
        string filePath = "flights.xml";

        XmlSerializer serializer = new XmlSerializer(typeof(Flight[]));
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        {
            serializer.Serialize(fs, flights);
        }
        Console.WriteLine($"  ✓ Масив серіалізовано у файл: {filePath}");

        Flight[]? restored = null;
        using (FileStream fs = new FileStream(filePath, FileMode.Open))
        {
            restored = (Flight[]?)serializer.Deserialize(fs);
        }

        if (restored != null)
        {
            Console.WriteLine($"  ✓ Масив відновлено з файлу. Кількість об'єктів: {restored.Length}");
        }
        Console.WriteLine();
    }

    static void DemonstrateJsonSerialization(Flight[] flights)
    {
        Console.WriteLine("JSON серіалізація:");
        string filePath = "flights.json";

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        string json = JsonSerializer.Serialize(flights, options);
        File.WriteAllText(filePath, json, Encoding.UTF8);
        Console.WriteLine($"  ✓ Масив серіалізовано у файл: {filePath}");

        string jsonContent = File.ReadAllText(filePath, Encoding.UTF8);
        Flight[]? restored = JsonSerializer.Deserialize<Flight[]>(jsonContent, options);

        if (restored != null)
        {
            Console.WriteLine($"  ✓ Масив відновлено з файлу. Кількість об'єктів: {restored.Length}");
        }
        Console.WriteLine();
    }

    static void DemonstrateCustomSerialization(Flight[] flights)
    {
        Console.WriteLine("Користувацька текстова серіалізація:");
        string filePath = "flights_custom.txt";

        using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
        {
            writer.WriteLine(flights.Length);
            foreach (var flight in flights)
            {
                writer.WriteLine($"{flight.Number}|{flight.Date:yyyy-MM-dd}|" +
                               $"{flight.DeparturePoint}|{flight.ArrivalPoint}|" +
                               $"{flight.DepartureTime:hh\\:mm\\:ss}|{flight.ArrivalTime:hh\\:mm\\:ss}");
            }
        }
        Console.WriteLine($"  ✓ Масив серіалізовано у файл: {filePath}");

        List<Flight> restored = new List<Flight>();
        using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
        {
            int count = int.Parse(reader.ReadLine() ?? "0");
            for (int i = 0; i < count; i++)
            {
                string? line = reader.ReadLine();
                if (line != null)
                {
                    string[] parts = line.Split('|');
                    restored.Add(new Flight
                    {
                        Number = parts[0],
                        Date = DateTime.Parse(parts[1]),
                        DeparturePoint = parts[2],
                        ArrivalPoint = parts[3],
                        DepartureTime = TimeSpan.Parse(parts[4]),
                        ArrivalTime = TimeSpan.Parse(parts[5])
                    });
                }
            }
        }

        Console.WriteLine($"  ✓ Масив відновлено з файлу. Кількість об'єктів: {restored.Count}");
        Console.WriteLine();
    }

    static void RestoreFromFiles()
    {
        if (File.Exists("flights.bin"))
        {
            DataContractSerializer serializer = new DataContractSerializer(typeof(Flight[]));
            using (FileStream fs = new FileStream("flights.bin", FileMode.Open))
            {
                Flight[]? restored = (Flight[]?)serializer.ReadObject(fs);
                if (restored != null)
                {
                    Console.WriteLine($"Відновлено з бінарного файлу: {restored.Length} об'єктів");
                    Console.WriteLine($"  Перший об'єкт: {restored[0]}");
                }
            }
        }
        if (File.Exists("flights.xml"))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Flight[]));
            using (FileStream fs = new FileStream("flights.xml", FileMode.Open))
            {
                Flight[]? restored = (Flight[]?)serializer.Deserialize(fs);
                if (restored != null)
                {
                    Console.WriteLine($"Відновлено з XML файлу: {restored.Length} об'єктів");
                    Console.WriteLine($"  Перший об'єкт: {restored[0]}");
                }
            }
        }
        if (File.Exists("flights.json"))
        {
            string json = File.ReadAllText("flights.json", Encoding.UTF8);
            Flight[]? restored = JsonSerializer.Deserialize<Flight[]>(json);
            if (restored != null)
            {
                Console.WriteLine($"Відновлено з JSON файлу: {restored.Length} об'єктів");
                Console.WriteLine($"  Перший об'єкт: {restored[0]}");
            }
        }
    }

    static void CompareArrayAndCollection(Flight[] flights)
    {
        Console.WriteLine("Серіалізація масиву:");
        string arrayFilePath = "flights_array.json";
        var options = new JsonSerializerOptions { WriteIndented = true };
        string arrayJson = JsonSerializer.Serialize(flights, options);
        File.WriteAllText(arrayFilePath, arrayJson, Encoding.UTF8);
        Console.WriteLine($"  ✓ Масив серіалізовано: {flights.Length} об'єктів");

        Console.WriteLine("\nСеріалізація колекції (List):");
        List<Flight> flightList = new List<Flight>(flights);
        string listFilePath = "flights_list.json";
        string listJson = JsonSerializer.Serialize(flightList, options);
        File.WriteAllText(listFilePath, listJson, Encoding.UTF8);
        Console.WriteLine($"  ✓ Список серіалізовано: {flightList.Count} об'єктів");

        string arrayContent = File.ReadAllText(arrayFilePath, Encoding.UTF8);
        Flight[]? restoredArray = JsonSerializer.Deserialize<Flight[]>(arrayContent, options);
        Console.WriteLine($"  ✓ Масив відновлено: {restoredArray?.Length ?? 0} об'єктів");

        string listContent = File.ReadAllText(listFilePath, Encoding.UTF8);
        List<Flight>? restoredList = JsonSerializer.Deserialize<List<Flight>>(listContent, options);
        Console.WriteLine($"  ✓ Список відновлено: {restoredList?.Count ?? 0} об'єктів");

        Console.WriteLine("\nПорівняння:");
        Console.WriteLine($"  Масив та колекція містять однакову кількість об'єктів: " +
                        $"{(restoredArray?.Length == restoredList?.Count ? "Так" : "Ні")}");
        if (restoredArray != null && restoredList != null && restoredArray.Length == restoredList.Count)
        {
            bool allEqual = true;
            for (int i = 0; i < restoredArray.Length; i++)
            {
                if (restoredArray[i].Number != restoredList[i].Number)
                {
                    allEqual = false;
                    break;
                }
            }
            Console.WriteLine($"  Всі об'єкти ідентичні: {(allEqual ? "Так" : "Ні")}");
        }
    }
}

