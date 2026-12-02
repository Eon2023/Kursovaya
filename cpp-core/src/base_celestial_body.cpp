#include "base_celestial_body.hpp"

#include <iostream>
#include <utility>

namespace planetary {

BaseCelestialBody::BaseCelestialBody(std::string_view name, double mass, double orbitRadius)
    : m_name{name}
    , m_mass{mass}
    , m_orbitRadius{orbitRadius}
    , m_angle{0.0}
    , m_catalogNumber{NextCatalogNumber()}
{
    if (m_mass <= 0.0) {
        std::cerr << "Ошибка: тело '" << m_name
                  << "' имеет не положительную массу. Установлено 1.0.\n";
        m_mass = 1.0;
    }
    if (m_orbitRadius <= 0.0) {
        std::cerr << "Ошибка: тело '" << m_name
                  << "' имеет не положительный радиус орбиты. Установлено 1.0.\n";
        m_orbitRadius = 1.0;
    }
    std::cout << "BaseCelestialBody(): " << m_name
              << " (кат. №" << m_catalogNumber << ")\n";
}

BaseCelestialBody::BaseCelestialBody(const BaseCelestialBody& other)
    : m_name{other.m_name}
    , m_mass{other.m_mass}
    , m_orbitRadius{other.m_orbitRadius}
    , m_angle{other.m_angle}
    , m_catalogNumber{NextCatalogNumber()}
{
    std::cout << "BaseCelestialBody(копия): " << m_name
              << " (кат. №" << m_catalogNumber << ")\n";
}

int BaseCelestialBody::NextCatalogNumber()
{
    return ++m_lastCatalogNumber;
}

std::string BaseCelestialBody::Header() const
{
    return m_name + " (масса " + std::to_string(m_mass) +
           ", орбита " + std::to_string(m_orbitRadius) + ")";
}

std::string BaseCelestialBody::Describe() const
{
    return Header() + ", скорость " + std::to_string(GetOrbitSpeed()) + " ед/с";
}

void BaseCelestialBody::UpdatePosition(double dt)
{
    m_angle += GetOrbitSpeed() / m_orbitRadius * dt;
}

void BaseCelestialBody::Print() const
{
    std::cout << Describe() << ", угол = " << m_angle << "\n";
}

} // namespace planetary