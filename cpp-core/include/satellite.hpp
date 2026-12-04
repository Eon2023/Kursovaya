#pragma once
#include "interfaces.hpp"
#include "base_celestial_body.hpp"
#include "base_celestial_body.hpp"

#include <memory>
#include <string_view>

namespace planetary {

class Satellite final : public BaseCelestialBody, public IOrbitable {
public:
    Satellite(std::string_view name, double mass, double orbitRadius);
    ~Satellite() override;

    Satellite(const Satellite& other);
    Satellite(Satellite&& other) noexcept = default;
    Satellite& operator=(const Satellite& other);
    Satellite& operator=(Satellite&& other) noexcept = default;

    [[nodiscard]] double GetOrbitSpeed() const override { return 1.0; }
    [[nodiscard]] std::unique_ptr<BaseCelestialBody> Clone() const override;

    // заменяет реализацию базового класса полностью
    std::string Describe() const override;
    void UpdatePosition(double dt) override;
    double GetAngle() const override;
};

} // namespace planetary