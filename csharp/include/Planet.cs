using System.Text;

namespace PlanetarySimulator;

/// <summary>
/// Планета — целое по отношению к спутникам (композиция) и пользователь звезды (агрегация).
/// </summary>
public sealed class Planet
{
    private readonly List<Satellite> _satellites = [];
    private double _angle;

    public Planet(string name, double mass, double orbitRadius, Star hostStar)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя планеты не может быть пустым.", nameof(name));
        }

        if (mass <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(mass), "Масса планеты должна быть положительной.");
        }

        ArgumentNullException.ThrowIfNull(hostStar);

        Name = name;
        Mass = mass;
        HostStar = hostStar;

        if (!hostStar.CanHostPlanet(orbitRadius))
        {
            orbitRadius = hostStar.MinimumOrbitRadius;
            Console.WriteLine(
                $"  [правило] Планета \"{name}\" подошла слишком близко к звезде \"{hostStar.Name}\": " +
                $"орбита скорректирована до {orbitRadius:N0} км");
        }

        OrbitRadius = orbitRadius;
    }

    public string Name { get; }

    public double Mass { get; }

    public double OrbitRadius { get; }

    public double Angle => _angle;

    /// <summary>Звезда, вокруг которой обращается планета. Агрегация: планета звездой не владеет.</summary>
    public Star HostStar { get; }

    public int SatelliteCount => _satellites.Count;

    /// <summary>
    /// Добавляет спутник. Композиция: спутник создаётся внутри планеты и наружу не возвращается.
    /// </summary>
    public void AddSatellite(string name, double mass, double orbitRadius)
    {
        _satellites.Add(new Satellite(name, mass, orbitRadius));
    }

    public void UpdatePosition(double dt)
    {
        const double baseSpeed = 0.5;
        _angle = baseSpeed / OrbitRadius * dt;

        foreach (Satellite satellite in _satellites)
        {
            satellite.UpdatePosition(dt);
        }
    }

    public override string ToString()
    {
        var result = new StringBuilder();
        result.Append($"Планета {Name}, масса {Mass:E2} кг, радиус орбиты {OrbitRadius:N0} км, ");
        result.Append($"угол {Angle:F4}, вокруг звезды {HostStar.Name}");

        foreach (Satellite satellite in _satellites)
        {
            result.Append('\n').Append("    ").Append(satellite);
        }

        return result.ToString();
    }
}
