using System;

namespace PlanetarySimulator;

public sealed class Satellite : BaseCelestialBody, IOrbitable
{
    public Satellite(string name, double mass, double orbitRadius)
        : base(name, mass, orbitRadius)
    {
        Console.WriteLine($"Satellite(): {Name}");
    }

    private Satellite(Satellite other) : base(other)
    {
        Console.WriteLine($"Satellite(копия): {Name}");
    }

    public override double GetOrbitSpeed() => 1.0;
    
    public override BaseCelestialBody Clone() => new Satellite(this);

    public override string Describe() => $"Спутник {Header()}";

    // Реализация IOrbitable
    public void UpdatePosition(double dt) => UpdatePositionBase(dt);
}