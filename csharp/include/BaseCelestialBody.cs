using System;

namespace PlanetarySimulator;

/// <summary>Абстрактное небесное тело: общее для планеты и спутника.</summary>
public abstract class BaseCelestialBody
{
    private static int _lastCatalogNumber = 0;
    private double _angle;

    protected BaseCelestialBody(string name, double mass, double orbitRadius)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));
        if (mass <= 0)
            throw new ArgumentOutOfRangeException(nameof(mass), "Масса должна быть положительной.");
        if (orbitRadius <= 0)
            throw new ArgumentOutOfRangeException(nameof(orbitRadius), "Радиус орбиты должен быть положительным.");

        Name = name;
        Mass = mass;
        OrbitRadius = orbitRadius;
        CatalogNumber = NextCatalogNumber();
    }

    protected BaseCelestialBody(BaseCelestialBody other)
    {
        Name = other.Name;
        Mass = other.Mass;
        OrbitRadius = other.OrbitRadius;
        CatalogNumber = NextCatalogNumber();
    }

    public static int NextCatalogNumber() => ++_lastCatalogNumber;

    public int CatalogNumber { get; }
    public string Name { get; }
    public double Mass { get; }
    public double OrbitRadius { get; }
    public double Angle => _angle;

    // чисто виртуальные методы (abstract)
    public abstract double GetOrbitSpeed();

    // виртуальный метод: можно переопределить
    public virtual string Describe() => 
        $"{Header()}, скорость {GetOrbitSpeed():F2} ед/с";

    public void UpdatePosition(double dt)
    {
        _angle += GetOrbitSpeed() / OrbitRadius * dt;
    }

    public override string ToString() => $"{Describe()}, угол {Angle:F4}";

    // protected: нужно наследникам для Describe(), но не остальному коду
    protected string Header() => 
        $"{Name} (масса {Mass:E2} кг, орбита {OrbitRadius:N0} км)";

    // для поверхностной копии (если понадобится) и для сравнения по содержимому
    public override bool Equals(object? obj)
    {
        return obj is BaseCelestialBody other 
            && Name == other.Name 
            && Math.Abs(Mass - other.Mass) < 0.001;
    }

    public override int GetHashCode() => HashCode.Combine(Name, Mass);
}