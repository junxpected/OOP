using System.Text.Json;

namespace lab28v11;

public class CarRepository
{
    private List<Car> _cars = new();

    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public void Add(Car car)
    {
        _cars.Add(car);
    }

    public List<Car> GetAll()
    {
        return _cars;
    }

    public Car? GetById(int id)
    {
        return _cars.FirstOrDefault(c => c.Id == id);
    }

    public async Task SaveToFileAsync(string filename)
    {
        try
        {
            await using FileStream stream = File.Create(filename);
            await JsonSerializer.SerializeAsync(stream, _cars, _options);
            Console.WriteLine($"Збережено у файл: {filename}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Помилка запису файлу: {ex.Message}");
        }
    }

    public async Task LoadFromFileAsync(string filename)
    {
        try
        {
            await using FileStream stream = File.OpenRead(filename);
            var loaded = await JsonSerializer.DeserializeAsync<List<Car>>(stream);

            if (loaded == null)
            {
                Console.WriteLine("Файл порожній або некоректний.");
                return;
            }

            _cars = loaded;
            Console.WriteLine($"Завантажено {_cars.Count} записів з файлу: {filename}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Файл не знайдено: {filename}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Помилка парсингу JSON: {ex.Message}");
        }
    }
}