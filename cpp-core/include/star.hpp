#pragma once

#include "base_celestial_body.hpp"

#include <string>
#include <string_view>

namespace planetary {

class Star {
public:
    Star(std::string_view name, double mass, double radius);
    ~Star();

    Star(const Star&) = delete;
    Star(Star&&) = delete;
    Star& operator=(const Star&) = delete;
    Star& operator=(Star&&) = delete;

    void Print() const;
    bool CanHostPlanet(double distance) const;

    // передача текущего объекта: звезда сообщает, что на неё поставили тело
    void ReportBody(const BaseCelestialBody& body) const;

    [[nodiscard]] const std::string& GetName() const { return m_name; }
    [[nodiscard]] double GetMass() const { return m_mass; }
    [[nodiscard]] double GetRadius() const { return m_radius; }

private:
    std::string m_name;
    double m_mass;
    double m_radius;
};

} // namespace planetary