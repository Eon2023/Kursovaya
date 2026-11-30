namespace PlanetarySimulator;

/// <summary>
/// Журнал наблюдений — внешний ресурс сеанса симуляции.
/// Ресурс освобождается явно через <see cref="IDisposable"/>, а не сборщиком мусора.
/// </summary>
public sealed class OrbitLog : IDisposable
{
    private bool _disposed;

    public OrbitLog(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Заголовок журнала не может быть пустым.", nameof(title));
        }

        Title = title;
        Console.WriteLine($"[+] журнал открыт: {Title}");
    }

    public string Title { get; }

    public void Write(string message)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Console.WriteLine($"    {message}");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Console.WriteLine($"[-] журнал закрыт: {Title}");
    }
}