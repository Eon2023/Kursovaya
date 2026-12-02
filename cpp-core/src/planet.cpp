#include "planet.hpp"

#include <iostream>
#include <utility>

namespace planetary {

Planet::Planet(std::string_view name, double mass, double orbitRadius,
               std::shared_ptr<Star> hostStar)
    : BaseCelestialBody{name, mass, orbitRadius}
    , m_hostStar{std::move(hostStar)}
{
    if (!m_hostStar) {
        std::cerr << "Ошибка: планета '" << m_name << "' создана без звезды.\n";
    } else if (!m_hostStar->CanHostPlanet(m_orbitRadius)) {
        std::cerr << "Ошибка: планета '" << m_name << "' слишком близко к '"
                  << m_hostStar->GetName() << "'.\n";
    }
    std::cout << "Planet(): " << m_name << "\n";
}

Planet::Planet(const Planet& other)
    : BaseCelestialBody{other}
    , m_hostStar{other.m_hostStar} // поверхностно: общая звезда (shared_ptr)
{
    // глубокая копия спутников: у копии свои объекты
    m_satellites.reserve(other.m_satellites.size());
    for (const auto& sat : other.m_satellites) {
        m_satellites.push_back(std::make_unique<Satellite>(*sat));
    }
    std::cout << "Planet(копия): " << m_name << "\n";
}

Planet& Planet::operator=(const Planet& other)
{
    if (this == &other) {
        return *this;
    }
    BaseCelestialBody::operator=(other);
    m_hostStar = other.m_hostStar;
    m_satellites.clear();
    m_satellites.reserve(other.m_satellites.size());
    for (const auto& sat : other.m_satellites) {
        m_satellites.push_back(std::make_unique<Satellite>(*sat));
    }
    std::cout << "Planet::operator=: " << m_name << "\n";
    return *this;
}

Planet::~Planet()
{
    std::cout << "~Planet: " << m_name << "\n";
}

void Planet::AddSatellite(std::string_view name, double mass, double orbitRadius)
{
    m_satellites.push_back(std::make_unique<Satellite>(name, mass, orbitRadius));
}

std::unique_ptr<BaseCelestialBody> Planet::Clone() const
{
    return std::make_unique<Planet>(*this);
}

std::string Planet::Describe() const
{
    std::string result = BaseCelestialBody::Describe(); // дополняем базу
    if (m_hostStar) {
        result += ", звезда " + m_hostStar->GetName();
    }
    result += ", спутников " + std::to_string(m_satellites.size());
    return result;
}

} // namespace planetary