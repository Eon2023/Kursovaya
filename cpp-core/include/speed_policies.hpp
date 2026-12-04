#pragma once
#include "interfaces.hpp"

namespace planetary {

class StandardSpeed : public ISpeedPolicy {
public:
    double GetSpeed(double /*orbitRadius*/) const override { return 0.5; }
    std::string_view GetName() const override { return "Стандартная скорость"; }
};

class FastSpeed : public ISpeedPolicy {
public:
    double GetSpeed(double /*orbitRadius*/) const override { return 1.0; }
    std::string_view GetName() const override { return "Ускоренная скорость"; }
};

} // namespace planetary