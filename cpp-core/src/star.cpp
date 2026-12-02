#include "star.hpp"

#include <iostream>

namespace planetary {

Star::Star(std::string_view name, double mass, double radius)
    : m_name{name}
    , m_mass{mass}
    , m_radius{radius}
{
    if (m_mass <= 0.0) {
        std::cerr << "Ошибка: звезда '" << m_name << "' имеет не положительную массу. Установлено 1.0.\n";
        m_mass = 1.0;
    }
    if (m_radius <= 0.0) {
        std::cerr << "Ошибка: звезда '" << m_name << "' имеет не положительный радиус. Установлено 1.0.\n";
        m_radius = 1.0;
    }
    std::cout << "Star(): " << m_name << "\n";
}

Star::~Star()
{
    std::cout << "~Star: " << m_name << "\n";
}

void Star::Print() const
{
    std::cout << "Звезда " << m_name << ", масса = " << m_mass
              << ", радиус = " << m_radius << "\n";
}

bool Star::CanHostPlanet(double distance) const
{
    constexpr double MIN_DISTANCE = 1.5;
    return distance >= m_radius * MIN_DISTANCE;
}

void Star::ReportBody(const BaseCelestialBody& body) const
{
    std::cout << "Звезда " << m_name << " приняла тело: " << body.Describe() << "\n";
}

} // namespace planetary