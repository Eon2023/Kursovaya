#include "base_celestial_body.hpp"
#include "interfaces.hpp"
#include "planet.hpp"
#include "satellite.hpp"
#include "star.hpp"
#include "speed_policies.hpp"
#include "exceptions.hpp"

#include <iostream>
#include <vector>
#include <memory>

using namespace planetary;

// Функция, работающая только через интерфейс IOrbitable
void AdvanceOrbit(IOrbitable& body, double dt) {
    body.UpdatePosition(dt);
}

int main() {
    std::cout << "=== 1. Демонстрация исключений ===\n";
    try {
        auto sun = std::make_shared<Star>("Солнце", 1.989e30, 696340.0);
        // Пытаемся создать планету с отрицательной массой
        Planet badMass("BadMass", -5.0, 1.5e8, sun, std::make_unique<StandardSpeed>());
    } catch (const InvalidMassException& e) {
        std::cout << "Перехвачено частное исключение: " << e.what() << "\n";
    } catch (const std::exception& e) {
        std::cout << "Перехвачено общее: " << e.what() << "\n";
    }

    std::cout << "\n=== 2. Раннее и позднее связывание ===\n";
    auto sun = std::make_shared<Star>("Солнце2", 1.989e30, 696340.0);
    std::unique_ptr<BaseCelestialBody> body = std::make_unique<Planet>(
        "Земля", 5.97e24, 1.5e8, sun, std::make_unique<StandardSpeed>()
    );
    
    // Раннее связывание: вызывается BaseCelestialBody::GetTypeName()
    std::cout << "Раннее связывание (GetTypeName): " << body->GetTypeName() << "\n";
    // Позднее связывание: вызывается Planet::Describe()
    std::cout << "Позднее связывание (Describe): " << body->Describe() << "\n";

    std::cout << "\n=== 3. dynamic_cast и интерфейсы ===\n";
    if (auto* orbitable = dynamic_cast<IOrbitable*>(body.get())) {
        std::cout << "Объект реализует IOrbitable. Двигаем...\n";
        AdvanceOrbit(*orbitable, 10.0);
    } else {
        std::cout << "Объект не поддерживает орбиту.\n";
    }

    std::cout << "\n=== 4. Динамическое конфигурирование поведения ===\n";
    auto earth = std::make_unique<Planet>("Земля", 5.97e24, 1.5e8, sun, std::make_unique<StandardSpeed>());
    std::cout << "Скорость до смены: " << earth->GetOrbitSpeed() << "\n";
    
    earth->SetPolicy(std::make_unique<FastSpeed>());
    std::cout << "Скорость после смены: " << earth->GetOrbitSpeed() << "\n";

    std::cout << "\n=== 5. Множественное наследование ===\n";
    earth->UpdatePosition(5.0); 
    std::cout << "Позиция планеты обновлена через IOrbitable.\n";

    std::cout << "\n=== 6. Сложное исключение (нарушение правила) ===\n";
    try {
        Planet closePlanet("Меркурий", 3.3e23, 100.0, sun, std::make_unique<StandardSpeed>());
    } catch (const OrbitTooCloseException& e) {
        std::cout << "Правило нарушено: " << e.what() << "\n";
        std::cout << "Вызывающий код решает, что делать.\n";
    }
    
    return 0;
}