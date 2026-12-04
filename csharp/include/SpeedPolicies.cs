namespace PlanetarySimulator;

public class StandardSpeed : ISpeedPolicy
{
    public double GetSpeed(double orbitRadius) => 0.5;
    public string PolicyName => "Стандартная скорость";
}

public class FastSpeed : ISpeedPolicy
{
    public double GetSpeed(double orbitRadius) => 1.0;
    public string PolicyName => "Ускоренная скорость";
}