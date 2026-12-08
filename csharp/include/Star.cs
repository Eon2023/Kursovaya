namespace PlanetarySimulator;

/// <summary>
/// Звезда — центральное тело планетной системы.
/// </summary>
public sealed class Star
{
    /// <summary>Минимально допустимое расстояние до планеты, в радиусах звезды.</summary>
    public const double MinimumOrbitFactor = 1.5;

    public Star(string name, double mass, double radius)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя звезды не может быть пустым.", nameof(name));
        }

        if (mass <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(mass), "Масса звезды должна быть положительной.");
        }

        if (radius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius), "Радиус звезды должен быть положительным.");
        }

        Name = name;
        Mass = mass;
        Radius = radius;
    }

    public string Name { get; }

    public double Mass { get; }

    public double Radius { get; }

    /// <summary>Наименьший радиус орбиты, на котором звезда может удерживать планету.</summary>
    public double MinimumOrbitRadius => Radius * MinimumOrbitFactor;

    /// <summary>Проверка правила предметной области: планета не должна подходить слишком близко.</summary>
    public bool CanHostPlanet(double distance) => distance >= MinimumOrbitRadius;

    // Аналог friend в C# - доступ внутри сборки
    internal void PrintInternalStatus()
    {
        Console.WriteLine($"[internal] Звезда {Name} имеет массу {Mass:E2} и радиус {Radius:N0}");
    }

    public void ReportBody(BaseCelestialBody body) =>
        Console.WriteLine($"Звезда {Name} приняла тело: {body.Describe()}");

    public override string ToString() =>
        $"Звезда {Name} (масса {Mass:E2} кг, радиус {Radius:N0} км)";
}
