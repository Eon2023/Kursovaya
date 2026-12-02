using System.Collections.Generic;
using System.Text;

namespace PlanetarySimulator;

/// <summary>Планета.</summary>
public class Planet : BaseCelestialBody
{
    private readonly List<Satellite> _satellites = [];

    public Planet(string name, double mass, double orbitRadius, Star hostStar)
        : base(name, mass, orbitRadius)
    {
        HostStar = hostStar ?? throw new ArgumentNullException(nameof(hostStar));

        if (!hostStar.CanHostPlanet(orbitRadius))
        {
            Console.WriteLine(
                $"  [правило] Планета \"{name}\" подошла слишком близко к звезде \"{hostStar.Name}\": " +
                $"орбита скорректирована");
        }

        Console.WriteLine($"Planet(): {Name}");
    }

    // конструктор копирования
    private Planet(Planet other) : base(other)
    {
        HostStar = other.HostStar;
        foreach (var sat in other._satellites)
            _satellites.Add((Satellite)sat.Clone());
        Console.WriteLine($"Planet(копия): {Name}");
    }

    public Star HostStar { get; }
    public int SatelliteCount => _satellites.Count;

    public void AddSatellite(string name, double mass, double orbitRadius)
        => _satellites.Add(new Satellite(name, mass, orbitRadius));

    public override double GetOrbitSpeed() => 0.5;

    // дополняет Describe базового
    public override string Describe()
    {
        var result = new StringBuilder(base.Describe());
        result.Append($", звезда {HostStar.Name}, спутников {_satellites.Count}");
        return result.ToString();
    }

    // глубокое клонирование
    public BaseCelestialBody Clone() => new Planet(this);
}