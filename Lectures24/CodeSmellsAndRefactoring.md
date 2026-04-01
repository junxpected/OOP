# Code Smells та рефакторинг: практичний аналіз

## Вибраний проєкт
Проєкт: `lab20`

Обраний файл для аналізу: `lab20/Initial/OrderProcessor.cs`, `lab20/Services/OrderService.cs`, `lab20/Models/Order.cs`.

---

## 1. Code Smell: "God Object" / багатозадачний метод

### Де знайдено
`lab20/Initial/OrderProcessor.cs`

### Опис запаху
Метод `ProcessOrder` виконує одразу кілька різних завдань:
- валідація замовлення,
- збереження в базі даних,
- відправка email,
- вивід результатів у консоль.

Це порушує принцип SRP (Single Responsibility Principle): клас має одну відповідальність.

### Техніка рефакторингу
- Виділити окремі сервіси: `IOrderValidator`, `IOrderRepository`, `IEmailService`.
- Застосувати інверсію залежностей і інжекцію сервісів у `OrderService`.

### Код до
```csharp
public class OrderProcessor
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine("Processing order...");

        if (order.TotalAmount <= 0)
        {
            Console.WriteLine("Order is invalid");
            return;
        }

        Console.WriteLine("Saving order to database...");
        Console.WriteLine("Sending email to customer...");

        order.Status = OrderStatus.Processed;
        Console.WriteLine("Order processed successfully");
    }
}
```

### Код після
```csharp
public class OrderService
{
    private readonly IOrderValidator _validator;
    private readonly IOrderRepository _repository;
    private readonly IEmailService _emailService;

    public OrderService(IOrderValidator validator, IOrderRepository repository, IEmailService emailService)
    {
        _validator = validator;
        _repository = repository;
        _emailService = emailService;
    }

    public bool ProcessOrder(Order order)
    {
        if (!_validator.IsValid(order))
        {
            order.Status = OrderStatus.Cancelled;
            return false;
        }

        order.Status = OrderStatus.Processed;
        _repository.Save(order);
        _emailService.SendOrderConfirmation(order);
        return true;
    }
}
```

### Переваги
- кожна відповідальність виділена в окремий компонент,
- клас `OrderService` став прозорішим і тестованим,
- код більш зручний для розширення і зміни.

---

## 2. Code Smell: "Feature Envy" / бізнес-логіка з залученням UI

### Де знайдено
`lab20/Services/OrderService.cs`

### Опис запаху
Сервіс `OrderService` містить `Console.WriteLine` всередині бізнес-логіки. Це означає, що клас відповідає одночасно за обробку замовлень і за вивід користувацького інтерфейсу.

### Техніка рефакторингу
- Вийняти повідомлення в консоль із сервіса.
- Нехай сервіс повертає результат операції, а UI-логіку виконує `Program.cs` або окремий клас презентації.

### Код до
```csharp
public void ProcessOrder(Order order)
{
    Console.WriteLine($"Processing order {order.Id}");

    if (!_validator.IsValid(order))
    {
        Console.WriteLine("Order validation failed");
        order.Status = OrderStatus.Cancelled;
        return;
    }

    order.Status = OrderStatus.Processed;
    _repository.Save(order);
    _emailService.SendOrderConfirmation(order);

    Console.WriteLine("Order processed successfully");
}
```

### Код після
```csharp
public bool ProcessOrder(Order order)
{
    if (!_validator.IsValid(order))
    {
        order.Status = OrderStatus.Cancelled;
        return false;
    }

    order.Status = OrderStatus.Processed;
    _repository.Save(order);
    _emailService.SendOrderConfirmation(order);
    return true;
}
```

`Program.cs` тепер може обробляти повідомлення:
```csharp
if (orderService.ProcessOrder(order))
{
    Console.WriteLine("Order processed successfully");
}
else
{
    Console.WriteLine("Order validation failed");
}
```

### Переваги
- бізнес-логіка відділена від презентації,
- сервіс можна протестувати без залежності від консолі,
- зміни формату виводу не зачіпатимуть логіку обробки замовлень.

---

## 3. Code Smell: "Primitive Obsession"

### Де знайдено
`lab20/Models/Order.cs`

### Опис запаху
Клас `Order` працює з низькорівневими примітивами: `string CustomerName`, `decimal TotalAmount`.
Такий підхід розповсюджує знання про структуру даних по всьому коду і не дозволяє локалізувати правила валідації.

### Техніка рефакторингу
- ввести значущі типи: `Customer`, `Money` чи `OrderAmount`.
- перенести правила валідації/форматування у відповідний об'єкт.

### Код до
```csharp
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Order(int id, string customerName, decimal totalAmount)
    {
        Id = id;
        CustomerName = customerName;
        TotalAmount = totalAmount;
        Status = OrderStatus.New;
    }
}
```

### Код після
```csharp
public class Order
{
    public int Id { get; }
    public Customer Customer { get; }
    public Money TotalAmount { get; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public Order(int id, Customer customer, Money totalAmount)
    {
        Id = id;
        Customer = customer;
        TotalAmount = totalAmount;
        Status = OrderStatus.New;
    }
}

public class Customer
{
    public string Name { get; }

    public Customer(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }
}

public class Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Amount = amount;
    }
}
```

### Переваги
- узагальненість імен дозволяє краще документувати бізнес-правила,
- інваріанти зберігаються в одному місці,
- зменшується кількість помилок через неправильне використання примітивних значень.

---

## Чому рефакторинг без тестів ризикований

Рефакторинг змінює структуру коду, але має зберегти поведінку. Без автоматичних тестів легко допустити такі помилки:

- втрата обробки невалідного замовлення;
- неправильне встановлення статусу `OrderStatus.Cancelled`;
- пропуск збереження замовлення в репозиторій;
- повторна відправка email на невалідне замовлення.

### Конкретний приклад
У `OrderService.ProcessOrder` є логіка:
```csharp
if (!_validator.IsValid(order))
{
    Console.WriteLine("Order validation failed");
    order.Status = OrderStatus.Cancelled;
    return;
}
```
Якщо під час рефакторингу ми перемістимо цей код, але заберемо рядок `order.Status = OrderStatus.Cancelled`, то невалідні замовлення залишаться в статусі `New`.

Без тесту, який перевіряє поведінку для невалідного замовлення, ця помилка може залишитися непоміченою.

### Висновок
Тести потрібні як страховка. Вони дозволяють змінювати внутрішню реалізацію, не боячись втратити бізнес-логіку.

---

## Підсумок

У `lab20` знайдено три запахи коду:
1. `OrderProcessor` порушує SRP,
2. `OrderService` поєднує бізнес-логіку з UI,
3. `Order` має primitive obsession.

Рефакторинг у таких випадках робить код більш гнучким, менше пов'язаним і легшим для тестування.

Щоб уникнути ризиків, треба додати автоматичні модульні тести для:
- валідних замовлень,
- невалідних замовлень,
- збереження в репозиторій,
- виклику email-сервісу.
