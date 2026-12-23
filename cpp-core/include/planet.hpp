#pragma once
#include "base_celestial_body.hpp"
#include "interfaces.hpp"
#include "satellite.hpp"
#include "star.hpp"
#include <iostream>
#include <memory>
#include <vector>
#include <functional>
#include <algorithm>

namespace planetary {

// Тип политики скорости: принимает радиус орбиты, возвращает скорость
using SpeedPolicyFunc = std::function<double(double)>;

class Planet final : public BaseCelestialBody, public IOrbitable {
public:
    Planet(std::string_view name, double mass, double orbitRadius,
           std::shared_ptr<Star> hostStar, SpeedPolicyFunc policy);
    ~Planet() override;

    Planet(const Planet& other);
    Planet& operator=(const Planet& other);
    
    void AddSatellite(std::string_view name, double mass, double orbitRadius);
    void SetPolicy(SpeedPolicyFunc policy);

    // Демонстрация захвата [this] в методе класса
    [[nodiscard]] long long CountHeavySatellites(double massRatio) const;

    double GetOrbitSpeed() const override;
    std::unique_ptr<BaseCelestialBody> Clone() const override;
    std::string Describe() const override;

    std::string GetTypeName() const { return "Планета"; }

    void UpdatePosition(double dt) override;
    double GetAngle() const override { return m_angle; }

private:
    std::shared_ptr<Star> m_hostStar;
    std::vector<std::unique_ptr<Satellite>> m_satellites;
    SpeedPolicyFunc m_policy; // п. 6: std::function в поле
};

inline std::ostream& operator<<(std::ostream& out, const BaseCelestialBody& body) {
    return out << body.Describe(); 
}

} // namespace planetary
