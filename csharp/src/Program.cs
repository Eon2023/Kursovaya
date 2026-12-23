using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlanetarySimulator;

// Аналог std::variant в C#: иерархия record для pattern matching в switch
public abstract record SimEvent;
public sealed record CollisionEvent(string BodyA, string BodyB, double EnergyReleased) : SimEvent;
public sealed record OrbitWarningEvent(string PlanetName, Distance CurrentDistance) : SimEvent;
public sealed record BodyCreatedEvent(string Name, string Type) : SimEvent;

internal static class Program
{
    // Аналог std::span<const Distance>
    private static Distance TotalDistance(ReadOnlySpan<Distance> distances)
    {
        var total = new Distance(0);
        foreach (var d in distances)
            total += d;
        return total;
    }

    // Замена обобщённой лямбды C++ (в C# используется обобщённый метод)
    private static void PrintSequence<T>(string title, IEnumerable<T> container)
    {
        Console.Write($"{title}: ");
        foreach (var item in container)
            Console.Write($"{item} | ");
        Console.WriteLine();
    }

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("========== ЛР 7: Коллекции .NET, LINQ, Лямбды (C#) ==========");

        // 1. КОЛЛЕКЦИИ
        Console.WriteLine("\n=== 1. Коллекции (T[], List, LinkedList, SortedDictionary, ReadOnlySpan) ===");

        // Массив T[] (аналог std::array)
        Distance[] innerOrbits = [
            new Distance(57_900_000), new Distance(108_200_000),
            new Distance(149_600_000), new Distance(227_900_000)
        ];

        // List<T> (аналог std::vector)
        var sun = new Star("Солнце", 1.989e30, 696_340);
        Func<double, double> standardPolicy = _ => 0.5;

        var systemFund = new List<BaseCelestialBody>
        {
            new Planet("Земля", 5.97e24, 1.5e8, sun, standardPolicy),
            new Planet("Марс", 6.42e23, 2.28e8, sun, standardPolicy),
            new Planet("Юпитер", 1.898e27, 7.78e8, sun, standardPolicy),
            new Satellite("Луна", 7.35e22, 384_400),
            new Satellite("Фобос", 1.07e16, 9376)
        };

        // LinkedList<T> (аналог std::list)
        var simQueue = new LinkedList<string>(["Земля", "Луна", "Марс", "Юпитер"]);
        var marsNode = simQueue.Find("Марс");
        if (marsNode != null)
            simQueue.AddBefore(marsNode, "Фобос");

        // SortedDictionary (аналог std::map)
        var massDirectory = new SortedDictionary<string, double>
        {
            ["Земля"] = 5.97e24,
            ["Юпитер"] = 1.898e27,
            ["Марс"] = 6.42e23
        };
        massDirectory["Луна"] = 7.35e22;

        Console.WriteLine("Справочник масс (SortedDictionary):");
        foreach (var (name, mass) in massDirectory)
            Console.WriteLine($"  {name}: {mass:E2} кг");

        // ReadOnlySpan<T> (аналог std::span)
        var customDists = new List<Distance> { new(100), new(250), new(500) };
        Console.WriteLine($"Сумма внутренних орбит (T[] -> Span): {TotalDistance(innerOrbits)}");
        Console.WriteLine($"Сумма первых двух орбит (Slice): {TotalDistance(innerOrbits.AsSpan(0, 2))}");

        // 2. АЛГОРИТМЫ (LINQ и методы коллекций)
        Console.WriteLine("\n=== 2. Методы коллекций и LINQ ===");

        // List.Sort (аналог std::sort)
        systemFund.Sort((a, b) => a.Mass.CompareTo(b.Mass));
        Console.WriteLine("Отсортировано по массе:");
        systemFund.ForEach(b => Console.WriteLine($"  {b.Name} ({b.Mass:E2} кг)"));

        // MinBy / MaxBy (аналог min_element / max_element)
        var minBody = systemFund.MinBy(b => b.OrbitRadius);
        var maxBody = systemFund.MaxBy(b => b.OrbitRadius);
        Console.WriteLine($"Минимальная орбита: {minBody?.Name}, максимальная: {maxBody?.Name}");

        // Contains / Find (аналог find / find_if)
        Console.WriteLine($"В очереди есть Фобос: {simQueue.Contains("Фобос")}");
        var heavyBody = systemFund.Find(b => b.Mass > 1e26);
        Console.WriteLine($"Первый газовый гигант (>1e26 кг): {heavyBody?.Name}");

        // Any (аналог std::any_of)
        Console.WriteLine($"Есть ли гигант > 1e27 кг: {systemFund.Any(b => b.Mass > 1e27)}");

        // ToList / Where().ToList() (аналог copy / copy_if)
        var allCopy = systemFund.ToList();
        var planetsOnly = systemFund.Where(b => b.Mass > 1e23).ToList();
        Console.WriteLine($"Скопировано крупных тел: {planetsOnly.Count}");

        // Select (аналог std::transform)
        var labels = systemFund.Select(b => $"[{b.Name}]").ToList();

        // Ленивый конвейер Where + Select (аналог std::views::filter | transform)
        Console.WriteLine("Ленивый LINQ-конвейер (орбита > 1e8 км):");
        var distantNames = systemFund
            .Where(b => b.OrbitRadius > 1e8)
            .Select(b => b.Name);

        foreach (var name in distantNames)
            Console.WriteLine($"  -> {name}");

        // Remove / RemoveAll (аналог remove + erase / erase_if)
        customDists.Remove(new Distance(250));
        systemFund.RemoveAll(b => b.Mass < 1e20);
        Console.WriteLine($"После RemoveAll(< 1e20 кг) осталось тел: {systemFund.Count}");

        // 3. АНАЛОГ STD::VARIANT (Switch expression)
        Console.WriteLine("\n=== 3. Pattern Matching по record (Журнал событий) ===");
        List<SimEvent> eventLog = [
            new BodyCreatedEvent("Земля", "Планета"),
            new OrbitWarningEvent("Меркурий", new Distance(45_000_000)),
            new CollisionEvent("Астероид-1", "Фобос", 4.2e15)
        ];

        foreach (var ev in eventLog)
        {
            string msg = ev switch
            {
                BodyCreatedEvent e => $"[СОЗДАНИЕ] Добавлено тело: {e.Name} ({e.Type})",
                OrbitWarningEvent e => $"[ТРЕВОГА] Планета {e.PlanetName} слишком близко: {e.CurrentDistance}",
                CollisionEvent e => $"[СТОЛКНОВЕНИЕ] {e.BodyA} и {e.BodyB}, энергия: {e.EnergyReleased:E2} Дж",
                _ => throw new ArgumentOutOfRangeException(nameof(ev))
            };
            Console.WriteLine(msg);
        }

        // 4. ЗАХВАТ ПЕРЕМЕННЫХ В C#
        Console.WriteLine("\n=== 4. Захват переменных в C# ===");
        double massThreshold = 1e24;
        Func<BaseCelestialBody, bool> countFilter = b => b.Mass > massThreshold;

        massThreshold = 1e26; // В C# лямбда захватывает саму переменную, поэтому увидит 1e26!
        Console.WriteLine($"После изменения порога на 1e26 лямбда находит тел: {systemFund.Count(countFilter)}");

        // 5. FUNC В ПОЛЕ ОБЪЕКТА
        Console.WriteLine("\n=== 5. Func<double, double> в поле (Смена скорости) ===");
        var earth = new Planet("Земля-Тест", 5.97e24, 1.5e8, sun, standardPolicy);
        earth.AddSatellite("Луна", 7.35e22, 384_400);
        earth.AddSatellite("Микроспутник", 1e10, 50_000);

        Console.WriteLine($"Крупных спутников Земли (>1% от массы): {earth.CountHeavySatellites(0.01)}");
        Console.WriteLine($"Текущая скорость Земли: {earth.GetOrbitSpeed():F2} ед/с");
        earth.SetPolicy(radius => 1.5e8 / radius * 2.5);
        Console.WriteLine($"Новая скорость Земли после SetPolicy: {earth.GetOrbitSpeed():F2} ед/с");

        // 6. АНАЛОГ ОБОБЩЁННОЙ ЛЯМБДЫ
        Console.WriteLine("\n=== 6. Обобщённый метод PrintSequence<T> ===");
        PrintSequence("Очередь (LinkedList)", simQueue);
        PrintSequence("Метки (List)", labels);
        PrintSequence("Эталонные орбиты (Array)", innerOrbits);
    }
}
