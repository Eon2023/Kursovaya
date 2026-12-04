#pragma once
#include <stdexcept>
#include <string>

namespace planetary {

class PlanetaryException : public std::runtime_error {
public:
    explicit PlanetaryException(const std::string& msg) : std::runtime_error(msg) {}
};

class InvalidMassException : public PlanetaryException {
public:
    explicit InvalidMassException(const std::string& name)
        : PlanetaryException("Ошибка: тело '" + name + "' имеет недопустимую массу (должна быть > 0).") {}
};

class OrbitTooCloseException : public PlanetaryException {
public:
    OrbitTooCloseException(const std::string& planetName, const std::string& starName)
        : PlanetaryException("Ошибка: планета '" + planetName + "' подошла слишком близко к звезде '" + starName + "'.") {}
};

} // namespace planetary