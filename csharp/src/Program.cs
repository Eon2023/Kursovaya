using System.Runtime.CompilerServices;
using System.Text;
using PlanetarySimulator;

namespace PlanetarySimulator;

/// <summary>Демонстрационная программа к лабораторной работе № 3 (часть 1, C#).</summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("==============================================================");
        Console.WriteLine(" ЛР 3. Часть 1. C# и управляемая память");
        Console.WriteLine("==============================================================");

        DemoCompositionAndAggregation();
        DemoRuleCheck();
        DemoReferencesAndCopies();
        DemoDispose();
        DemoGarbageCollector();

        Console.WriteLine();
        Console.WriteLine("==============================================================");
        Console.WriteLine(" Программа завершена");
        Console.WriteLine("==============================================================");
    }

    // ---------------------------------------------------------------- 1
    private static void DemoCompositionAndAggregation()
    {
        Console.WriteLine();
        Console.WriteLine("--- 1. Композиция (Planet - Satellite) и агрегация (Planet - Star) ---");

        var sun = new Star("Солнце", 1.989e30, 696_340);
        var earth = new Planet("Земля", 5.97e24, 1.5e8, sun);

        // Композиция: спутники создаются внутри планеты, снаружи их не видно.
        earth.AddSatellite("Луна", 7.35e22, 384_400);
        earth.AddSatellite("Фобос", 1.07e16, 9_376);

        Console.WriteLine(sun);
        Console.WriteLine(earth);
        Console.WriteLine($"Спутников у планеты: {earth.SatelliteCount}");

        // Агрегация: звезда создана снаружи и передана готовой. Планета хранит ссылку,
        // но не создаёт звезду и не отвечает за её существование.
        Star sirius = new("Сириус", 4.0e30, 1.19e6);
        var siriusB = new Planet("Сириус-b", 1.0e27, 2.0e8, sirius);
        siriusB.AddSatellite("Сириус-b-I", 1.0e22, 500_000);

        Console.WriteLine();
        Console.WriteLine(siriusB);
        Console.WriteLine($"Ссылка на звезду одна и та же: {(ReferenceEquals(siriusB.HostStar, sirius) ? "да" : "нет")}");
        Console.WriteLine($"Звезда жива, пока на неё есть ссылка: {sirius}");
    }

    // ---------------------------------------------------------------- 2
    private static void DemoRuleCheck()
    {
        Console.WriteLine();
        Console.WriteLine("--- 2. Проверка правила предметной области ---");

        var sun = new Star("Солнце", 1.989e30, 696_340);
        Console.WriteLine($"Минимальный радиус орбиты: {sun.MinimumOrbitRadius:N0} км");
        Console.WriteLine("Пробуем создать планету на расстоянии 100 км от звезды...");

        var bad = new Planet("Горячая", 1.0e22, 100, sun);
        Console.WriteLine(bad);
    }

    // ---------------------------------------------------------------- 3
    private static void DemoReferencesAndCopies()
    {
        Console.WriteLine();
        Console.WriteLine("--- 3. Ссылки и копии: класс и структура ---");

        var sun = new Star("Солнце", 1.989e30, 696_340);
        var earth = new Planet("Земля", 5.97e24, 1.5e8, sun);
        earth.AddSatellite("Луна", 7.35e22, 384_400);

        // Присваивание копирует ссылку, а не объект.
        Planet samePlanet = earth;
        samePlanet.AddSatellite("Фобос", 1.07e16, 9_376);

        Console.WriteLine($"earth и samePlanet — один объект: {(ReferenceEquals(earth, samePlanet) ? "да" : "нет")}");
        Console.WriteLine($"Спутников у earth после изменения через samePlanet: {earth.SatelliteCount}");
        Console.WriteLine(earth);

        // Структура ведёт себя как значение: копия независима.
        OrbitalPosition orbit = new(1.5e8, 0);
        OrbitalPosition shifted = orbit.Moved(0, 3.0e7);

        Console.WriteLine();
        Console.WriteLine($"Исходная позиция: {orbit}, расстояние до звезды: {orbit.DistanceToCenter:N0} км");
        Console.WriteLine($"Сдвинутая копия: {shifted}, расстояние до звезды: {shifted.DistanceToCenter:N0} км");
        Console.WriteLine("Структура — тип-значение: изменение копии не затрагивает исходную переменную");
    }

    // ---------------------------------------------------------------- 4
    private static void DemoDispose()
    {
        Console.WriteLine();
        Console.WriteLine("--- 4. Освобождение ресурса: IDisposable и using ---");

        using (var log = new OrbitLog("Сеанс симуляции"))
        {
            log.Write("создана система: Солнце + Земля");
            log.Write("добавлен спутник: Луна");
        }

        Console.WriteLine("После блока using: ресурс журнала освобождён, но объект ещё существует");
    }

    // ---------------------------------------------------------------- 5
    private static void DemoGarbageCollector()
    {
        Console.WriteLine();
        Console.WriteLine("--- 5. Сборщик мусора: объект уничтожается не при выходе из блока ---");

        WeakReference<Planet> planetRef = CreateTemporaryPlanet();
        Console.WriteLine($"Сразу после выхода из метода объект жив: {Alive(planetRef)}");

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Console.WriteLine($"После GC.Collect() объект жив: {Alive(planetRef)}");
        Console.WriteLine("Сборщик мусора уничтожил объект тогда, когда сам решил, а не при выходе из блока");
    }

    /// <summary>
    /// Проверяет, жив ли объект. Метод не встраивается, чтобы временные ссылки
    /// вызывающего метода не продлевали объекту жизнь.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string Alive(WeakReference<Planet> reference)
    {
        bool alive = reference.TryGetTarget(out Planet? target);
        GC.KeepAlive(target);
        return alive ? "да" : "нет";
    }

    /// <summary>Создаёт временную планету в отдельном методе, чтобы JIT не удерживал локальную ссылку.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference<Planet> CreateTemporaryPlanet()
    {
        var sun = new Star("Временная звезда", 1.0e30, 500_000);
        var planet = new Planet("Временная планета", 1.0e22, 1.0e7, sun);
        planet.AddSatellite("Временный спутник", 1.0e18, 10_000);

        return new WeakReference<Planet>(planet);
    }
}
