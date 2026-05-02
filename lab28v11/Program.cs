using lab28v11;

// --- Створення об'єктів ---

var toyota = new Manufacturer { Name = "Toyota", Country = "Японія", Founded = 1937 };
var bmw    = new Manufacturer { Name = "BMW",    Country = "Німеччина", Founded = 1916 };
var ford   = new Manufacturer { Name = "Ford",   Country = "США",      Founded = 1903 };

var repo = new CarRepository();

repo.Add(new Car { Id = 1, Model = "Camry",   Year = 2022, Price = 26000, Manufacturer = toyota });
repo.Add(new Car { Id = 2, Model = "Corolla", Year = 2021, Price = 22000, Manufacturer = toyota });
repo.Add(new Car { Id = 3, Model = "X5",      Year = 2023, Price = 65000, Manufacturer = bmw    });
repo.Add(new Car { Id = 4, Model = "Mustang", Year = 2020, Price = 35000, Manufacturer = ford   });

// --- Збереження у JSON ---

const string filename = "cars.json";

await repo.SaveToFileAsync(filename);

// --- Завантаження з JSON ---

var repo2 = new CarRepository();
await repo2.LoadFromFileAsync(filename);

// --- Виведення всіх ---

Console.WriteLine("\n=== Всі автомобілі ===");
foreach (var car in repo2.GetAll())
{
    Console.WriteLine($"  {car}");
    Console.WriteLine($"    Виробник: {car.Manufacturer}");
}

// --- Пошук по ID ---

Console.WriteLine("\n=== Пошук по ID = 3 ===");
var found = repo2.GetById(3);
if (found != null)
    Console.WriteLine($"  Знайдено: {found}");
else
    Console.WriteLine("  Не знайдено.");

// --- Пошук неіснуючого ---

Console.WriteLine("\n=== Пошук по ID = 99 ===");
var notFound = repo2.GetById(99);
if (notFound != null)
    Console.WriteLine($"  Знайдено: {notFound}");
else
    Console.WriteLine("  Не знайдено.");