using System;
using System.Collections.Generic;
using System.Text;

namespace PlanetarySimulator;

internal static class Program
{
    // 1. Перегрузка методов: поиск по имени и по ID
    private static BaseCelestialBody? Find(List<BaseCelestialBody> bodies, string name)
    {
        return bodies.FirstOrDefault(b => b.Name == name);
    }

    private static BaseCelestialBody? Find(List<BaseCelestialBody> bodies, int catalogNumber)
    {
        return bodies.FirstOrDefault(b => b.CatalogNumber == catalogNumber);
    }

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("========== ЛР 6. C# ==========");

        // 1. Перегрузка операторов (Distance)
        Console.WriteLine("\n--- 1. Перегрузка операторов и Equals (Distance) ---");
        var d1 = new Distance(100, 500);
        var d2 = new Distance(50);
        var total = d1 * 2 + d2;
        
        Console.WriteLine($"Сумма: {total}");
        Console.WriteLine($"d2 < d1: {d2 < d1}");
        Console.WriteLine($"d1 == new Distance(100500): {d1 == new Distance(100500)}");

        // 2. Перегрузка функций (поиск)
        Console.WriteLine("\n--- 2. Перегрузка методов (поиск) ---");
        var sun = new Star("Солнце", 1.989e30, 696_340);
        var fund = new List<BaseCelestialBody>
        {
            new Planet("Земля", 5.97e24, 1.5e8, sun, new StandardSpeed()),
            new Satellite("Луна", 7.35e22, 384_400)
        };

        var foundByName = Find(fund, "Земля");
        var foundByNum = Find(fund, 2);

        Console.WriteLine($"Поиск по имени 'Земля': {foundByName?.Name ?? "не найдено"}");
        Console.WriteLine($"Поиск по номеру 2: {foundByNum?.Name ?? "не найдено"}");

        // 3. Вывод через ToString (полиморфизм)
        Console.WriteLine("\n--- 3. Полиморфный вывод (ToString) ---");
        foreach (var body in fund)
        {
            Console.WriteLine(body); // Вызывает переопределенный ToString()
        }

        // 4. Обобщенный метод Percent
        Console.WriteLine("\n--- 4. Обобщенный метод Percent ---");
        Console.WriteLine($"Процент (int): {SpaceMath.Percent(3, 12)}%");
        Console.WriteLine($"Процент (double): {SpaceMath.Percent(1.5, 6.0)}%");

        // 5. Обобщенный класс Catalog
        Console.WriteLine("\n--- 5. Обобщенный класс Catalog ---");
        var planetCatalog = new Catalog<Planet>("Планеты");
        planetCatalog.Add(new Planet("Марс", 6.42e23, 2.28e8, sun, new StandardSpeed()));
        planetCatalog.Add(new Planet("Венера", 4.87e24, 1.08e8, sun, new StandardSpeed()));

        Console.WriteLine($"В каталоге {planetCatalog.Name}: {planetCatalog.Size} объектов.");
        Console.WriteLine($"Первый объект: {planetCatalog[0]}"); // Возвращает Planet

        // Второй тип для обобщения
        var satCatalog = new Catalog<Satellite>("Спутники");
        satCatalog.Add(new Satellite("Фобос", 1.07e16, 9376.0));
        Console.WriteLine($"В каталоге {satCatalog.Name}: {satCatalog.Size} объектов.");

        // 6. Обобщенный метод внутри класса (TakeAll)
        Console.WriteLine("\n--- 6. Обобщенный метод TakeAll ---");
        var allOrbitable = new Catalog<IOrbitable>("Все орбитальные");
        allOrbitable.TakeAll(planetCatalog); // Переносим планеты в общий каталог

        Console.WriteLine($"После переноса: в общем каталоге {allOrbitable.Size}, в старом {planetCatalog.Size}");

        // 7. Аналог friend (internal)
        Console.WriteLine("\n--- 7. Аналог friend (internal) ---");
        sun.PrintInternalStatus(); // Работает, так как мы в той же сборке

        Console.WriteLine("\n========== Программа завершена ==========");
    }
}