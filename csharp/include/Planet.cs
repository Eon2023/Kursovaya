using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlanetarySimulator;

public class Planet : BaseCelestialBody, IOrbitable
{
    private readonly List<Satellite> _satellites = [];
    private Func<double, double> _speedPolicy; // Аналог std::function<double(double)>

    public Planet(string name, double mass, double orbitRadius, Star hostStar, Func<double, double> speedPolicy)
        : base(name, mass, orbitRadius)
    {
        HostStar = hostStar ?? throw new ArgumentNullException(nameof(hostStar));
        _speedPolicy = speedPolicy ?? throw new ArgumentNullException(nameof(speedPolicy));

        if (!HostStar.CanHostPlanet(orbitRadius))
            throw new OrbitTooCloseException(Name, HostStar.Name);
    }

    private Planet(Planet other) : base(other)
    {
        HostStar = other.HostStar;
        _speedPolicy = other._speedPolicy;
        foreach (var sat in other._satellites)
            _satellites.Add((Satellite)sat.Clone());
    }

    public Star HostStar { get; }
    public int SatelliteCount => _satellites.Count;

    public void SetPolicy(Func<double, double> policy)
    {
        _speedPolicy = policy ?? throw new ArgumentNullException(nameof(policy));
        Console.WriteLine($"Планета {Name} сменила политику скорости.");
    }

    // Аналог захвата [this] в C#
    public int CountHeavySatellites(double massRatio)
        => _satellites.Count(sat => sat.Mass > this.Mass * massRatio);

    public void AddSatellite(string name, double mass, double orbitRadius)
        => _satellites.Add(new Satellite(name, mass, orbitRadius));

    public override double GetOrbitSpeed() => _speedPolicy(OrbitRadius);

    public override BaseCelestialBody Clone() => new Planet(this);

    public override string Describe()
    {
        var result = new StringBuilder(base.Describe());
        result.Append($", звезда {HostStar.Name}, спутников {_satellites.Count}");
        return result.ToString();
    }

    public void UpdatePosition(double dt)
    {
        UpdatePositionBase(dt);
        foreach (var sat in _satellites)
            sat.UpdatePosition(dt);
    }
}
