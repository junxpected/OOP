using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

// Клас персонажа з 5+ властивостями
[XmlRoot("GameCharacter")]
public class GameCharacter
{
    [XmlElement("ID")]
    public int Id { get; set; }

    [XmlElement("Name")]
    public string Name { get; set; } = "";

    [XmlElement("Class")]
    public string Class { get; set; } = "";

    [XmlElement("Level")]
    public int Level { get; set; }

    [XmlElement("Health")]
    public int Health { get; set; }

    [XmlElement("IsAlive")]
    public bool IsAlive { get; set; }

    // Це поле не потрапить ні в JSON, ні в XML
    [JsonIgnore]
    [XmlIgnore]
    public string InternalDebugInfo { get; set; } = "debug_only";
}

// Обгортка для колекції (потрібна для XmlSerializer)
[XmlRoot("Characters")]
public class CharacterCollection
{
    [XmlElement("GameCharacter")]
    public List<GameCharacter> Characters { get; set; } = new();
}

class Program
{
    static void Main(string[] args)
    {
        // Підготовка даних
        var characters = new List<GameCharacter>
        {
            new GameCharacter { Id = 1, Name = "Shadow", Class = "Thief",   Level = 5,  Health = 80,  IsAlive = true  },
            new GameCharacter { Id = 2, Name = "Guard",  Class = "Soldier", Level = 3,  Health = 100, IsAlive = true  },
            new GameCharacter { Id = 3, Name = "Boss",   Class = "Captain", Level = 10, Health = 0,   IsAlive = false }
        };

        Directory.CreateDirectory("output");

        //JSON 
        Console.WriteLine("=== JSON Серіалізація ===");
        SerializeToJson(characters);
        Console.WriteLine();

        Console.WriteLine("=== JSON Десеріалізація ===");
        var fromJson = DeserializeFromJson();
        if (fromJson != null)
            PrintCharacters(fromJson);
        Console.WriteLine();

        //XML
        Console.WriteLine("=== XML Серіалізація ===");
        SerializeToXml(characters);
        Console.WriteLine();

        Console.WriteLine("=== XML Десеріалізація ===");
        var fromXml = DeserializeFromXml();
        if (fromXml != null)
            PrintCharacters(fromXml);
        Console.WriteLine();

        //  Порівняння розмірів файлів
        CompareFileSizes();
    }

    // Серіалізація в JSON
    static void SerializeToJson(List<GameCharacter> characters)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(characters, options);
            File.WriteAllText("output/characters.json", json);

            Console.WriteLine("Збережено у output/characters.json");
            Console.WriteLine("Вміст файлу:");
            Console.WriteLine(json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Помилка запису JSON: {ex.Message}");
        }
    }

    // Десеріалізація з JSON
    static List<GameCharacter>? DeserializeFromJson()
    {
        try
        {
            string json = File.ReadAllText("output/characters.json");
            var result = JsonSerializer.Deserialize<List<GameCharacter>>(json);
            if (result == null)
            {
                Console.WriteLine("JSON файл порожній або некоректний");
                return null;
            }
            Console.WriteLine("Успішно зчитано з JSON:");
            return result;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл characters.json не знайдено");
            return null;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Помилка парсингу JSON: {ex.Message}");
            return null;
        }
    }

    // Серіалізація в XML
    static void SerializeToXml(List<GameCharacter> characters)
    {
        try
        {
            var collection = new CharacterCollection { Characters = characters };
            var serializer = new XmlSerializer(typeof(CharacterCollection));

            using (StreamWriter writer = new StreamWriter("output/characters.xml"))
            {
                serializer.Serialize(writer, collection);
            }

            Console.WriteLine("Збережено у output/characters.xml");
            Console.WriteLine("Вміст файлу:");
            Console.WriteLine(File.ReadAllText("output/characters.xml"));
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Помилка запису XML: {ex.Message}");
        }
    }

    // Десеріалізація з XML
    static List<GameCharacter>? DeserializeFromXml()
    {
        try
        {
            var serializer = new XmlSerializer(typeof(CharacterCollection));

            using (StreamReader reader = new StreamReader("output/characters.xml"))
            {
                var collection = (CharacterCollection?)serializer.Deserialize(reader);
                if (collection == null)
                {
                    Console.WriteLine("XML файл порожній");
                    return null;
                }
                Console.WriteLine("Успішно зчитано з XML:");
                return collection.Characters;
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл characters.xml не знайдено");
            return null;
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка парсингу XML: {ex.Message}");
            return null;
        }
    }

    // Виведення списку персонажів
    static void PrintCharacters(List<GameCharacter> characters)
    {
        foreach (var c in characters)
        {
            string status = c.IsAlive ? "живий" : "мертвий";
            Console.WriteLine($"  [{c.Id}] {c.Name} | {c.Class} | рівень {c.Level} | HP {c.Health} | {status}");
            // InternalDebugInfo не виводиться бо воно [JsonIgnore][XmlIgnore]
        }
    }

    // Порівняння розмірів файлів
    static void CompareFileSizes()
    {
        Console.WriteLine("=== Порівняння розмірів файлів ===");

        long jsonSize = new FileInfo("output/characters.json").Length;
        long xmlSize  = new FileInfo("output/characters.xml").Length;

        Console.WriteLine($"JSON: {jsonSize} байт");
        Console.WriteLine($"XML:  {xmlSize} байт");
        Console.WriteLine($"XML більший на {xmlSize - jsonSize} байт ({(double)xmlSize / jsonSize:F2}x)");
    }
}