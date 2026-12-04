using System;
using System.Collections.Generic;
using System.Text;

namespace PlanetarySimulator;

internal static class Program
{
    // Функция, работающая через интерфейс
    private static void AdvanceOrbit(IOrbitable body, double dt)
    {
        body.UpdatePosition(dt);
    }

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("========== ЛР 5. C# ==========");

        // 1. Исключения и finally
        Console.WriteLine("\n--- 1. Демонстрация исключений и блока finally ---");
        try
        {
            var sun = new Star("Солнце", 1.989e30, 696_340);
            var bad = new Planet("BadMass", -5.0, 1.5e8, sun, new StandardSpeed());
        }
        catch (InvalidMassException e)
        {
            Console.WriteLine($"Перехвачено частное: {e.Message}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Перехвачено общее: {e.Message}");
        }
        finally
        {
            Console.WriteLine("[finally] Блок выполнен при любом исходе.");
        }

        // 2. Раннее и позднее связывание
        Console.WriteLine("\n--- 2. Раннее и позднее связывание ---");
        var sun2 = new Star("Солнце2", 1.989e30, 696_340);
        BaseCelestialBody body = new Planet("Земля", 5.97e24, 1.5e8, sun2, new StandardSpeed());
        
        // Раннее связывание (метод не virtual, вызывается по типу ссылки)
        Console.WriteLine($"Раннее связывание (GetTypeName): {body.GetTypeName()}");
        // Позднее связывание (метод virtual, вызывается по типу объекта)
        Console.WriteLine($"Позднее связывание (Describe): {body.Describe()}");

        // 3. Проверка типа is / as и интерфейсы
        Console.WriteLine("\n--- 3. Проверка типа (is / as) ---");
        if (body is IOrbitable orbitable)
        {
            Console.WriteLine("Объект реализует IOrbitable. Двигаем...");
            AdvanceOrbit(orbitable, 10.0);
        }

        // 4. Динамическое конфигурирование
        Console.WriteLine("\n--- 4. Динамическое конфигурирование ---");
        var earth = new Planet("Земля", 5.97e24, 1.5e8, sun2, new StandardSpeed());
        Console.WriteLine($"Скорость до смены: {earth.GetOrbitSpeed()}");
        earth.SetPolicy(new FastSpeed());
        Console.WriteLine($"Скорость после смены: {earth.GetOrbitSpeed()}");

        // 5. Сортировка через IComparable
        Console.WriteLine("\n--- 5. Стандартный интерфейс IComparable (сортировка) ---");
        var planets = new List<BaseCelestialBody>
        {
            new Planet("Венера", 4.87e24, 1.08e8, sun2, new StandardSpeed()),
            new Planet("Земля", 5.97e24, 1.5e8, sun2, new StandardSpeed()),
            new Planet("Марс", 6.42e23, 2.28e8, sun2, new StandardSpeed())
        };
        
        planets.Sort(); // Вызовет CompareTo
        Console.WriteLine("Отсортированные планеты:");
        foreach (var p in planets)
            Console.WriteLine($"  {p.Name}");

        // 6. Исключение нарушения правила
        Console.WriteLine("\n--- 6. Нарушение правила (исключение) ---");
        try
        {
            var closePlanet = new Planet("Меркурий", 3.3e23, 100.0, sun2, new StandardSpeed());
        }
        catch (OrbitTooCloseException e)
        {
            Console.WriteLine($"Правило нарушено: {e.Message}");
        }

        Console.WriteLine("\n========== Программа завершена ==========");
    }
}
