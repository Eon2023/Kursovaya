using System;
using System.Collections.Generic;
using System.Text;

namespace PlanetarySimulator;

public class Planet : BaseCelestialBody, IOrbitable
{
    private readonly List<Satellite> _satellites = [];
    private ISpeedPolicy _policy;

    public Planet(string name, double mass, double orbitRadius, Star hostStar, ISpeedPolicy policy)
        : base(name, mass, orbitRadius)
    {
        HostStar = hostStar ?? throw new ArgumentNullException(nameof(hostStar));
        _policy = policy ?? throw new ArgumentNullException(nameof(policy));

        if (!HostStar.CanHostPlanet(orbitRadius))
            throw new OrbitTooCloseException(Name, HostStar.Name);

        Console.WriteLine($"Planet(): {Name} (политика: {_policy.PolicyName})");
    }

    private Planet(Planet other) : base(other)
    {
        HostStar = other.HostStar;
        _policy = new StandardSpeed();
        foreach (var sat in other._satellites)
            _satellites.Add((Satellite)sat.Clone());
        
        Console.WriteLine($"Planet(копия): {Name}");
    }

    public Star HostStar { get; }
    public int SatelliteCount => _satellites.Count;

    public void SetPolicy(ISpeedPolicy policy)
    {
        _policy = policy;
        Console.WriteLine($"Планета {Name} сменила политику на: {_policy.PolicyName}");
    }

    public void AddSatellite(string name, double mass, double orbitRadius)
        => _satellites.Add(new Satellite(name, mass, orbitRadius));

    public override double GetOrbitSpeed() => _policy.GetSpeed(OrbitRadius);

    public override BaseCelestialBody Clone() => new Planet(this);

    public override string Describe()
    {
        var result = new StringBuilder(base.Describe());
        result.Append($", звезда {HostStar.Name}, спутников {_satellites.Count}");
        return result.ToString();
    }

    // Реализация IOrbitable
    public void UpdatePosition(double dt)
    {
        UpdatePositionBase(dt);
        foreach (var sat in _satellites)
            sat.UpdatePosition(dt);
    }
}