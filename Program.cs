using System;
using System.Collections.Generic;
using System.Linq;

//
// ===== Strategy Interface =====
//

public interface ICostStrategy
{
    decimal CalculateCost(decimal basePrice);
}

public class NormalCostStrategy : ICostStrategy
{
    public decimal CalculateCost(decimal basePrice)
    {
        if (basePrice < 0)
            throw new ArgumentException("Base price cannot be negative.");
        return basePrice;
    }
}

public class DiscountCostStrategy : ICostStrategy
{
    private readonly decimal discountPercent;

    public DiscountCostStrategy(decimal discountPercent)
    {
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentException("Discount percent must be between 0 and 100.");
        this.discountPercent = discountPercent;
    }

    public decimal CalculateCost(decimal basePrice)
    {
        if (basePrice < 0)
            throw new ArgumentException("Base price cannot be negative.");

        return basePrice * (1 - discountPercent / 100m);
    }
}

//
// ===== Tariff =====
//

public class Tariff
{
    public string Name { get; }
    public decimal BasePrice { get; }
    private readonly ICostStrategy strategy;

    public Tariff(string name, decimal basePrice, ICostStrategy strategy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tariff name cannot be empty.");

        if (basePrice < 0)
            throw new ArgumentException("Base price cannot be negative.");

        Name = name;
        BasePrice = basePrice;
        this.strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public decimal GetFinalCost() => strategy.CalculateCost(BasePrice);

    public override string ToString()
    {
        return $"{Name}: base {BasePrice} → final {GetFinalCost():0.00}";
    }
}

//
// ===== Firm =====
//

public class Firm
{
    private readonly List<Tariff> tariffs = new List<Tariff>();

    public void AddTariff(Tariff tariff)
    {
        if (tariff == null)
            throw new ArgumentNullException(nameof(tariff));
        tariffs.Add(tariff);
    }

    public IReadOnlyList<Tariff> GetAllTariffs() => tariffs.AsReadOnly();

    public Tariff FindCheapestTariff()
    {
        if (tariffs.Count == 0)
            throw new InvalidOperationException("No tariffs available.");
        return tariffs.OrderBy(t => t.GetFinalCost()).First();
    }
}

//
// ===== Main Program =====
//

public class Program
{
    public static void Main()
    {
        var firm = new Firm();

        while (true)
        {
            Console.WriteLine("\n===== МЕНЮ =====");
            Console.WriteLine("1. Добавить тариф");
            Console.WriteLine("2. Показать все тарифы");
            Console.WriteLine("3. Найти самый дешёвый тариф");
            Console.WriteLine("4. Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        AddTariffFromConsole(firm);
                        break;
                    case "2":
                        ShowTariffs(firm);
                        break;
                    case "3":
                        ShowCheapestTariff(firm);
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Некорректный выбор.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }

    //
    // ==== БЕЗОПАСНЫЙ ВВОД ЧИСЕЛ ====
    //

    // Безопасный ввод decimal
    private static decimal ReadDecimal()
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal value))
                return value;

            Console.Write("Ошибка! Введите корректное число: ");
        }
    }

    // Безопасный ввод decimal с ограничением диапазона
    private static decimal ReadDecimalInRange(decimal min, decimal max)
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal value))
            {
                if (value >= min && value <= max)
                    return value;

                Console.Write($"Значение должно быть от {min} до {max}. Повторите ввод: ");
                continue;
            }

            Console.Write("Ошибка! Введите корректное число: ");
        }
    }

    //
    // ==== Adding tariffs ====
    //

    private static void AddTariffFromConsole(Firm firm)
    {
        Console.Write("Введите название тарифа: ");
        string name = Console.ReadLine();

        Console.Write("Введите базовую цену (0 — 1 000 000): ");
        decimal price = ReadDecimalInRange(0, 1_000_000);

        Console.WriteLine("Выберите тип тарифа:");
        Console.WriteLine("1 — обычный");
        Console.WriteLine("2 — со скидкой");

        string type = Console.ReadLine();
        ICostStrategy strategy;

        if (type == "1")
        {
            strategy = new NormalCostStrategy();
        }
        else if (type == "2")
        {
            Console.Write("Введите скидку в % (0–100): ");
            decimal discount = ReadDecimalInRange(0, 100);
            strategy = new DiscountCostStrategy(discount);
        }
        else
        {
            throw new Exception("Неверный тип тарифа.");
        }

        firm.AddTariff(new Tariff(name, price, strategy));
        Console.WriteLine("Тариф успешно добавлен!");
    }

    private static void ShowTariffs(Firm firm)
    {
        var tariffs = firm.GetAllTariffs();

        if (tariffs.Count == 0)
        {
            Console.WriteLine("Тарифов пока нет.");
            return;
        }

        Console.WriteLine("\nСписок тарифов:");
        foreach (var t in tariffs)
            Console.WriteLine("  " + t);
    }

    private static void ShowCheapestTariff(Firm firm)
    {
        var cheapest = firm.FindCheapestTariff();
        Console.WriteLine($"\nСамый дешёвый тариф: {cheapest.Name} ({cheapest.GetFinalCost():0.00})");
    }
}
