namespace PlanetarySimulator;

/// <summary>
/// Спутник — часть планеты. Создаётся только планетой и живёт, пока жива планета.
/// </summary>
public sealed class Satellite
{
    private double _angle;

    public Satellite(string name, double mass, double orbitRadius)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя спутника не может быть пустым.", nameof(name));
        }

        if (mass <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(mass), "Масса спутника должна быть положительной.");
        }

        if (orbitRadius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orbitRadius), "Радиус орбиты спутника должен быть положительным.");
        }

        Name = name;
        Mass = mass;
        OrbitRadius = orbitRadius;
    }

    public string Name { get; }

    public double Mass { get; }

    public double OrbitRadius { get; }

    public double Angle => _angle;

    public void UpdatePosition(double dt)
    {
        const double baseSpeed = 1.0;
        _angle += baseSpeed / OrbitRadius * dt;
    }

    public override string ToString() =>
        $"Спутник {Name}, масса {Mass:E2} кг, радиус орбиты {OrbitRadius:N0} км, угол {Angle:F4}";
}
