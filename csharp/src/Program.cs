using System.Text;

namespace PlanetarySimulator;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("========== ЛР 4. C# ==========");

        DemoInheritanceAndAbstract();
        DemoConstructors();
        DemoCloneAndCopy();
        DemoThisAndStatic();
        DemoEqualsAndHashCode();

        Console.WriteLine("========== Программа завершена ==========");
    }

    private static void DemoInheritanceAndAbstract()
    {
        Console.WriteLine("\n--- 1. Абстрактный класс и наследники ---");
        var sun = new Star("Солнце", 1.989e30, 696_340);
        BaseCelestialBody planet = new Planet("Земля", 5.97e24, 1.5e8, sun);
        BaseCelestialBody sat = new Satellite("Луна", 7.35e22, 384_400);

        Console.WriteLine(planet.Describe());
        Console.WriteLine(sat.Describe());
    }

    private static void DemoConstructors()
    {
        Console.WriteLine("\n--- 2. Конструкторы и порядок вызовов ---");
        var sun = new Star("Солнце2", 1.989e30, 696_340);
        var planet = new Planet("Марс", 6.42e23, 2.28e8, sun);
        planet.AddSatellite("Фобос", 1.07e16, 9376);
    }

    private static void DemoCloneAndCopy()
    {
        Console.WriteLine("\n--- 3. Клонирование и копия ---");
        var sun = new Star("Солнце3", 1.989e30, 696_340);
        var original = new Planet("Юпитер", 1.9e27, 7.78e8, sun);
        original.AddSatellite("Ио", 8.9e22, 421_700);

        var clone = (Planet)original.Clone();
        clone.AddSatellite("Европа", 4.8e22, 670_900);

        Console.WriteLine($"Оригинал спутников: {original.SatelliteCount}");
        Console.WriteLine($"Клон спутников:     {clone.SatelliteCount}");
        Console.WriteLine("Клон глубокий: добавление спутника не затронуло оригинал");
    }

    private static void DemoThisAndStatic()
    {
        Console.WriteLine("\n--- 4. this и статические члены ---");
        var sun = new Star("Солнце4", 1.989e30, 696_340);
        var planet = new Planet("Венера", 4.87e24, 1.08e8, sun);

        sun.ReportBody(planet);
        Console.WriteLine($"Следующий номер каталога: {BaseCelestialBody.NextCatalogNumber()}");
    }

    private static void DemoEqualsAndHashCode()
    {
        Console.WriteLine("\n--- 5. Сравнение по содержимому (Equals / GetHashCode) ---");
        var a = new Satellite("Луна", 7.35e22, 384_400);
        var b = new Satellite("Луна", 7.35e22, 384_400);

        Console.WriteLine($"Equals: {a.Equals(b)}");
        Console.WriteLine($"HashCode совпадает: {a.GetHashCode() == b.GetHashCode()}");
    }
}
