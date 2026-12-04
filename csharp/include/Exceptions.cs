using System;

namespace PlanetarySimulator;

public class PlanetaryException : Exception
{
    public PlanetaryException(string message) : base(message) { }
}

public class InvalidMassException : PlanetaryException
{
    public InvalidMassException(string name)
        : base($"Ошибка: тело '{name}' имеет недопустимую массу (должна быть > 0).") { }
}

public class OrbitTooCloseException : PlanetaryException
{
    public OrbitTooCloseException(string planetName, string starName)
        : base($"Ошибка: планета '{planetName}' подошла слишком близко к звезде '{starName}'.") { }
}
