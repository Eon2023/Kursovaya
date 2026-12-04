#pragma once
#include <memory>
#include <string>
#include <string_view>

namespace planetary {

class BaseCelestialBody {
public:
    virtual ~BaseCelestialBody() = default;

    virtual double GetOrbitSpeed() const = 0;
    virtual std::unique_ptr<BaseCelestialBody> Clone() const = 0;
    virtual std::string Describe() const;

    // Невиртуальный метод для демонстрации раннего связывания
    std::string GetTypeName() const { return "Небесное тело"; }

    void UpdatePosition(double dt);
    void Print() const;

    [[nodiscard]] const std::string& GetName() const { return m_name; }
    [[nodiscard]] double GetMass() const { return m_mass; }
    [[nodiscard]] double GetOrbitRadius() const { return m_orbitRadius; }
    [[nodiscard]] double GetAngle() const { return m_angle; }
    [[nodiscard]] int GetCatalogNumber() const { return m_catalogNumber; }

    static int NextCatalogNumber();

protected:
    BaseCelestialBody(std::string_view name, double mass, double orbitRadius);
    BaseCelestialBody(const BaseCelestialBody& other);

    [[nodiscard]] std::string Header() const;

    std::string m_name;
    double m_mass;
    double m_orbitRadius;
    double m_angle;

private:
    int m_catalogNumber;
    inline static int m_lastCatalogNumber{0};
};

} // namespace planetary