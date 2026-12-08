#pragma once
#include "speed_policies.hpp"
#include "base_celestial_body.hpp"
#include "interfaces.hpp"
#include "satellite.hpp"
#include "star.hpp"
#include <iostream>
#include <memory>
#include <vector>

namespace planetary {

class Planet final : public BaseCelestialBody, public IOrbitable { // final добавим для чистоты
public:
    Planet(std::string_view name, double mass, double orbitRadius,
           std::shared_ptr<Star> hostStar, std::unique_ptr<ISpeedPolicy> policy);
    ~Planet() override;

    Planet(const Planet& other);
    Planet& operator=(const Planet& other);
    
    void AddSatellite(std::string_view name, double mass, double orbitRadius);
    void SetPolicy(std::unique_ptr<ISpeedPolicy> policy);

    double GetOrbitSpeed() const override;
    std::unique_ptr<BaseCelestialBody> Clone() const override;
    std::string Describe() const override;

    // Скрываем метод базового класса для демонстрации раннего связывания
    std::string GetTypeName() const { return "Планета"; }

    // Реализация IOrbitable
    void UpdatePosition(double dt) override;
    double GetAngle() const override { return m_angle; } // берем из базы

private:
    std::shared_ptr<Star> m_hostStar;
    std::vector<std::unique_ptr<Satellite>> m_satellites;
    std::unique_ptr<ISpeedPolicy> m_policy;
};

// Оператор вывода для всей иерархии
inline std::ostream& operator<<(std::ostream& out, const BaseCelestialBody& body) {
    return out << body.Describe(); 
}

} // namespace planetary