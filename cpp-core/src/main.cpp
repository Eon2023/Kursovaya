#include "base_celestial_body.hpp"
#include "interfaces.hpp"
#include "planet.hpp"
#include "satellite.hpp"
#include "star.hpp"
#include "speed_policies.hpp"
#include "exceptions.hpp"
#include "space_math.hpp"
#include "catalog.hpp"

#include <iostream>
#include <vector>
#include <memory>
#include <string>

using namespace planetary;

// 1. Перегрузка функций (поиск)
const BaseCelestialBody* Find(const std::vector<std::unique_ptr<BaseCelestialBody>>& bodies, const std::string& name) {
    for (const auto& b : bodies) {
        if (b->GetName() == name) return b.get();
    }
    return nullptr;
}

const BaseCelestialBody* Find(const std::vector<std::unique_ptr<BaseCelestialBody>>& bodies, int catalogNumber) {
    for (const auto& b : bodies) {
        if (b->GetCatalogNumber() == catalogNumber) return b.get();
    }
    return nullptr;
}

int main() {
    std::cout << "=== 1. Перегрузка операторов (Distance) ===\n";
    Distance d1{100, 500}; 
    Distance d2{50};
    Distance total = d1 * 2 + d2; 
    std::cout << "Сумма: " << total << "\n";
    std::cout << std::boolalpha;
    std::cout << "d2 < d1: " << (d2 < d1) << "\n"; 

    std::cout << "\n=== 2. Перегрузка функций (поиск) ===\n";
    auto sun = std::make_shared<Star>("Солнце", 1.989e30, 696340.0);
    std::vector<std::unique_ptr<BaseCelestialBody>> fund;
    fund.push_back(std::make_unique<Planet>("Земля", 5.97e24, 1.5e8, sun, std::make_unique<StandardSpeed>()));
    fund.push_back(std::make_unique<Satellite>("Луна", 7.35e22, 384400.0));

    const auto* foundByName = Find(fund, "Земля");
    const auto* foundByNum = Find(fund, 2); 

    std::cout << "Поиск по имени 'Земля': " << (foundByName ? foundByName->GetName() : "не найдено") << "\n";
    std::cout << "Поиск по номеру 2: " << (foundByNum ? foundByNum->GetName() : "не найдено") << "\n";

    std::cout << "\n=== 3. Оператор << для иерархии ===\n";
    for (const auto& b : fund) {
        std::cout << *b << "\n"; 
    }

    std::cout << "\n=== 4. Шаблонная функция Percent ===\n";
    try {
        std::cout << "Процент (int): " << Percent(3, 12) << "%\n";
        std::cout << "Процент (double): " << Percent(1.5, 6.0) << "%\n";
    } catch (const std::exception& e) {
        std::cout << "Ошибка: " << e.what() << "\n";
    }

    std::cout << "\n=== 5. Шаблонный класс Catalog ===\n";
    Catalog<Planet> planetCatalog{"Планеты"};
    planetCatalog.Add(std::make_unique<Planet>("Марс", 6.42e23, 2.28e8, sun, std::make_unique<StandardSpeed>()));
    planetCatalog.Add(std::make_unique<Planet>("Венера", 4.87e24, 1.08e8, sun, std::make_unique<StandardSpeed>()));
    
    std::cout << "В каталоге " << planetCatalog.GetName() << ": " << planetCatalog.Size() << " объектов.\n";
    std::cout << "Первый объект: " << planetCatalog[0] << "\n";

    // Второй тип для шаблона
    Catalog<Satellite> satCatalog{"Спутники"};
    satCatalog.Add(std::make_unique<Satellite>("Фобос", 1.07e16, 9376.0));
    std::cout << "В каталоге " << satCatalog.GetName() << ": " << satCatalog.Size() << " объектов.\n";

    std::cout << "\n=== 6. Шаблонный метод TakeAll ===\n";
    Catalog<IOrbitable> allOrbitable{"Все орбитальные"};
    allOrbitable.TakeAll(planetCatalog); 
    
    std::cout << "После переноса: в общем каталоге " << allOrbitable.Size() 
              << ", в старом " << planetCatalog.Size() << "\n";

    return 0;
}