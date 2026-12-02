namespace PlanetarySimulator;

/// <summary>Спутник. Запрещено наследование: sealed.</summary>
public sealed class Satellite : BaseCelestialBody
{
    public Satellite(string name, double mass, double orbitRadius)
        : base(name, mass, orbitRadius)
    {
        Console.WriteLine($"Satellite(): {Name}");
    }

    // конструктор копирования для Clone()
    private Satellite(Satellite other) : base(other)
    {
        Console.WriteLine($"Satellite(копия): {Name}");
    }

    // чисто виртуальный метод
    public override double GetOrbitSpeed() => 1.0;

    // полностью заменяет Describe базового
    public override string Describe() => $"Спутник {Header()}";

    // глубокое клонирование: возвращает BaseCelestialBody
    public BaseCelestialBody Clone() => new Satellite(this);
}