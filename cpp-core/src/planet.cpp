#include "planet.hpp"
#include "exceptions.hpp"
#include <iostream>

namespace planetary {

Planet::Planet(std::string_view name, double mass, double orbitRadius,
               std::shared_ptr<Star> hostStar, std::unique_ptr<ISpeedPolicy> policy)
    : BaseCelestialBody{name, mass, orbitRadius}, m_hostStar{std::move(hostStar)}, m_policy{std::move(policy)}
{
    if (!m_hostStar) throw std::invalid_argument("Планета создана без звезды.");
    if (!m_hostStar->CanHostPlanet(m_orbitRadius)) {
        throw OrbitTooCloseException(m_name, m_hostStar->GetName());
    }
    std::cout << "Planet(): " << m_name << " (политика: " << m_policy->GetName() << ")\n";
}

Planet::~Planet() { std::cout << "~Planet: " << m_name << "\n"; }

Planet::Planet(const Planet& other)
    : BaseCelestialBody{other}, m_hostStar{other.m_hostStar}
{
    for (const auto& sat : other.m_satellites) {
        m_satellites.push_back(std::make_unique<Satellite>(*sat));
    }
    m_policy = std::make_unique<StandardSpeed>();
    std::cout << "Planet(копия): " << m_name << "\n";
}

Planet& Planet::operator=(const Planet& other) {
    if (this == &other) return *this;
    BaseCelestialBody::operator=(other);
    m_hostStar = other.m_hostStar;
    m_satellites.clear();
    for (const auto& sat : other.m_satellites) m_satellites.push_back(std::make_unique<Satellite>(*sat));
    m_policy = std::make_unique<StandardSpeed>();
    return *this;
}

void Planet::AddSatellite(std::string_view name, double mass, double orbitRadius) {
    m_satellites.push_back(std::make_unique<Satellite>(name, mass, orbitRadius));
}

void Planet::SetPolicy(std::unique_ptr<ISpeedPolicy> policy) {
    m_policy = std::move(policy);
    std::cout << "Планета " << m_name << " сменила политику на: " << m_policy->GetName() << "\n";
}

double Planet::GetOrbitSpeed() const { return m_policy->GetSpeed(m_orbitRadius); }

std::unique_ptr<BaseCelestialBody> Planet::Clone() const { return std::make_unique<Planet>(*this); }

std::string Planet::Describe() const {
    std::string result = BaseCelestialBody::Describe();
    if (m_hostStar) result += ", звезда " + m_hostStar->GetName();
    result += ", спутников " + std::to_string(m_satellites.size());
    return result;
}

void Planet::UpdatePosition(double dt) {
    m_angle += GetOrbitSpeed() / m_orbitRadius * dt; 
    for (const auto& sat : m_satellites) {
        sat->UpdatePosition(dt);
    }
}

} // namespace planetary