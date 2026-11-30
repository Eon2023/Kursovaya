namespace PlanetarySimulator;

/// <summary>
/// Координаты тела на орбите. Тип-значение: присваивание копирует значение целиком.
/// </summary>
public readonly struct OrbitalPosition
{
    public OrbitalPosition(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double X { get; }

    public double Y { get; }

    public double DistanceToCenter => Math.Sqrt((X * X) + (Y * Y));

    public OrbitalPosition Moved(double dx, double dy) => new(X + dx, Y + dy);

    public override string ToString() => $"({X:F2}; {Y:F2})";
}
