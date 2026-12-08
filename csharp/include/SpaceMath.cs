using System;
using System.Globalization;

namespace PlanetarySimulator;

/// <summary>Значимый тип: расстояние.</summary>
public readonly struct Distance : IEquatable<Distance>, IComparable<Distance>
{
    public long Meters { get; }

    public Distance(long meters)
    {
        Meters = meters;
    }

    // Конструктор для удобства: километры и метры
    public Distance(long km, int m) : this(km * 1000 + m) { }

    // Арифметические операторы
    public static Distance operator +(Distance left, Distance right) 
        => new(left.Meters + right.Meters);

    public static Distance operator *(Distance dist, int count) 
        => new(dist.Meters * count);

    // Сравнение
    public static bool operator ==(Distance left, Distance right) 
        => left.Meters == right.Meters;

    public static bool operator !=(Distance left, Distance right) 
        => !(left == right);

    public static bool operator <(Distance left, Distance right) 
        => left.Meters < right.Meters;

    public static bool operator >(Distance left, Distance right) 
        => left.Meters > right.Meters;

    // Equals и GetHashCode (обязательно при перегрузке ==)
    public bool Equals(Distance other) => Meters == other.Meters;
    public override bool Equals(object? obj) => obj is Distance other && Equals(other);
    public override int GetHashCode() => Meters.GetHashCode();

    // CompareTo (для сортировки)
    public int CompareTo(Distance other) => Meters.CompareTo(other.Meters);

    // Вывод (в C# вместо operator<< используется ToString)
    public override string ToString() 
        => $"{Meters / 1000},{Meters % 1000:D3} км";
}