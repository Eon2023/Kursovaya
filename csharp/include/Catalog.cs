using System;
using System.Collections.Generic;
using System.Linq;

namespace PlanetarySimulator;

/// <summary>Обобщенный каталог, принимающий только IOrbitable.</summary>
public class Catalog<T> where T : IOrbitable
{
    private readonly List<T> _items = [];
    private readonly string _name;

    public Catalog(string name) => _name = name;

    public string Name => _name;
    public int Size => _items.Count;

    // Нешаблонный метод
    public void Add(T item) => _items.Add(item);

    // Индексатор (аналог operator[])
    public T this[int index] => _items[index];

    // Шаблонный метод (свой параметр U)
    public void TakeAll<U>(Catalog<U> other) where U : T
    {
        foreach (var item in other.ReleaseAll())
        {
            // В C# приведение (T)item сработает, так как U : T
            _items.Add(item);
        }
    }

    public List<T> ReleaseAll()
    {
        var released = new List<T>(_items);
        _items.Clear();
        return released;
    }
}

/// <summary>Статический класс для математических функций.</summary>
public static class SpaceMath
{
    // Обобщенный метод с концептом INumber (доступен с .NET 7)
    public static double Percent<T>(T part, T whole) where T : System.Numerics.INumber<T>
    {
        if (whole == T.Zero)
            throw new DivideByZeroException("Percent: whole == 0");
            
        return 100.0 * double.CreateChecked(part) / double.CreateChecked(whole);
    }
}