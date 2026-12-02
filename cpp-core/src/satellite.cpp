#include "satellite.hpp"

#include <iostream>
#include <utility>

namespace planetary {

Satellite::Satellite(std::string_view name, double mass, double orbitRadius)
    : BaseCelestialBody{name, mass, orbitRadius}
{
    std::cout << "Satellite(): " << m_name << "\n";
}

Satellite::Satellite(const Satellite& other)
    : BaseCelestialBody{other}
{
    std::cout << "Satellite(копия): " << m_name << "\n";
}

Satellite& Satellite::operator=(const Satellite& other)
{
    if (this == &other) {
        return *this;
    }
    BaseCelestialBody::operator=(other);
    return *this;
}

Satellite::~Satellite()
{
    std::cout << "~Satellite: " << m_name << "\n";
}

std::unique_ptr<BaseCelestialBody> Satellite::Clone() const
{
    return std::make_unique<Satellite>(*this);
}

std::string Satellite::Describe() const
{
    return "Спутник " + Header();
}

} // namespace planetary