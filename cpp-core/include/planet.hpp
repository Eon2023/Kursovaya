#pragma once

#include "base_celestial_body.hpp"
#include "satellite.hpp"
#include "star.hpp"

#include <memory>
#include <string_view>
#include <vector>

namespace planetary {

class Planet : public BaseCelestialBody {
public:
    Planet(std::string_view name, double mass, double orbitRadius,
           std::shared_ptr<Star> hostStar);
    ~Planet() override;

    Planet(const Planet& other);
    Planet(Planet&& other) noexcept = default;
    Planet& operator=(const Planet& other);
    Planet& operator=(Planet&& other) noexcept = default;

    void AddSatellite(std::string_view name, double mass, double orbitRadius);

    [[nodiscard]] double GetOrbitSpeed() const override { return 0.5; }
    [[nodiscard]] std::unique_ptr<BaseCelestialBody> Clone() const override;

    // дополняет реализацию базового класса
    std::string Describe() const override;

    [[nodiscard]] std::size_t GetSatelliteCount() const { return m_satellites.size(); }
    [[nodiscard]] std::shared_ptr<Star> GetHostStar() const { return m_hostStar; }

private:
    std::shared_ptr<Star> m_hostStar;
    std::vector<std::unique_ptr<Satellite>> m_satellites;
};

} // namespace planetary