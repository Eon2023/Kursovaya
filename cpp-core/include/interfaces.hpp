#pragma once
#include <string_view>

namespace planetary {

// Контракт: объект может двигаться по орбите
class IOrbitable {
public:
    virtual ~IOrbitable() = default;
    virtual void UpdatePosition(double dt) = 0;
    virtual double GetAngle() const = 0;
};

// Контракт: правило расчёта скорости
class ISpeedPolicy {
public:
    virtual ~ISpeedPolicy() = default;
    virtual double GetSpeed(double orbitRadius) const = 0;
    virtual std::string_view GetName() const = 0;
};

} // namespace planetary