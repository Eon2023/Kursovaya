using System;

namespace PlanetarySimulator;

public abstract class BaseCelestialBody : IComparable<BaseCelestialBody>
{
    private static int _lastCatalogNumber = 0;
    private double _angle;

    protected BaseCelestialBody(string name, double mass, double orbitRadius)
    {
        if (mass <= 0)
            throw new InvalidMassException(name);
        if (orbitRadius <= 0)
            throw new ArgumentOutOfRangeException(nameof(orbitRadius), "Радиус орбиты должен быть положительным.");

        Name = name;
        Mass = mass;
        OrbitRadius = orbitRadius;
        CatalogNumber = ++_lastCatalogNumber;
    }

    protected BaseCelestialBody(BaseCelestialBody other)
    {
        Name = other.Name;
        Mass = other.Mass;
        OrbitRadius = other.OrbitRadius;
        CatalogNumber = ++_lastCatalogNumber;
    }

    public int CatalogNumber { get; }
    public string Name { get; }
    public double Mass { get; }
    public double OrbitRadius { get; }
    public double Angle => _angle;

    // Раннее связывание: не виртуальный метод (в C# всё виртуально, если не указано обратное, но для раннего связывания мы можем использовать невиртуальное свойство или метод)
    // В C# методы не виртуальны по умолчанию, поэтому это уже раннее связывание.
    public string GetTypeName() => "Небесное тело";

    public abstract double GetOrbitSpeed();
    public abstract BaseCelestialBody Clone();
    
    public virtual string Describe() => $"{Header()}, скорость {GetOrbitSpeed():F2} ед/с";

    protected void UpdatePositionBase(double dt) => _angle += GetOrbitSpeed() / OrbitRadius * dt;

    public override string ToString() => $"{Describe()}, угол {Angle:F4}";

    protected string Header() => $"{Name} (масса {Mass:E2} кг, орбита {OrbitRadius:N0} км)";

    // Стандартный интерфейс для сортировки
    public int CompareTo(BaseCelestialBody? other)
    {
        if (other == null) return 1;
        return string.Compare(Name, other.Name, StringComparison.Ordinal);
    }
}