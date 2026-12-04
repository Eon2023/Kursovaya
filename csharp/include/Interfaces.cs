using System;

namespace PlanetarySimulator;

// Контракт: тело может двигаться по орбите
public interface IOrbitable
{
    void UpdatePosition(double dt);
    double Angle { get; }
}

// Контракт: правило расчета скорости
public interface ISpeedPolicy
{
    double GetSpeed(double orbitRadius);
    string PolicyName { get; }
}