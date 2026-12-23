#include "base_celestial_body.hpp"
#include "planet.hpp"
#include "satellite.hpp"
#include "star.hpp"
#include "space_math.hpp"

#include <iostream>
#include <array>
#include <vector>
#include <list>
#include <map>
#include <span>
#include <algorithm>
#include <ranges>
#include <variant>
#include <memory>
#include <string>
#include <numeric>

using namespace planetary;

// Вспомогательный шаблон для std::visit
template <typename... Handlers>
struct Overloaded : Handlers... {
    using Handlers::operator()...;
};

// п. 3: События симуляции для std::variant
struct CollisionEvent {
    std::string bodyA;
    std::string bodyB;
    double energyReleased;
};

struct OrbitWarningEvent {
    std::string planetName;
    Distance currentDistance;
};

struct BodyCreatedEvent {
    std::string name;
    std::string type;
};

using SimEvent = std::variant<CollisionEvent, OrbitWarningEvent, BodyCreatedEvent>;

// п. 1: std::span — единая функция для vector, array и их срезов
Distance TotalDistance(std::span<const Distance> distances) {
    Distance total{0};
    for (const auto& d : distances) {
        total += d;
    }
    return total;
}

int main() {
    std::cout << "========== ЛР 7: STL, Алгоритмы, Лямбды (C++20) ==========\n";

    // ---------------------------------------------------------
    // 1. КОНТЕЙНЕРЫ
    // ---------------------------------------------------------
    std::cout << "\n=== 1. Контейнеры (array, vector, list, map, span) ===\n";

    // std::array: фиксированный набор эталонных орбит (Меркурий, Венера, Земля, Марс)
    const std::array<Distance, 4> INNER_ORBITS{
        Distance{57'900'000}, Distance{108'200'000}, Distance{149'600'000}, Distance{227'900'000}
    };

    // std::vector: полиморфное хранение иерархии через умные указатели
    auto sun = std::make_shared<Star>("Солнце", 1.989e30, 696340.0);
    std::vector<std::unique_ptr<BaseCelestialBody>> systemFund;
    
    auto standardPolicy = [](double) { return 0.5; };
    systemFund.push_back(std::make_unique<Planet>("Земля", 5.97e24, 1.5e8, sun, standardPolicy));
    systemFund.push_back(std::make_unique<Planet>("Марс", 6.42e23, 2.28e8, sun, standardPolicy));
    systemFund.push_back(std::make_unique<Planet>("Юпитер", 1.898e27, 7.78e8, sun, standardPolicy));
    systemFund.push_back(std::make_unique<Satellite>("Луна", 7.35e22, 384400.0));
    systemFund.push_back(std::make_unique<Satellite>("Фобос", 1.07e16, 9376.0));

    // std::list: очередь тел на расчёт гравитационных возмущений (частые вставки/удаления в середине)
    std::list<std::string> simQueue{"Земля", "Луна", "Марс", "Юпитер"};
    simQueue.insert(std::next(simQueue.begin(), 2), "Фобос"); // быстрая вставка в середину

    // std::map: справочник "имя тела -> масса (кг)" с автоматической сортировкой по алфавиту
    std::map<std::string, double> massDirectory{
        {"Земля", 5.97e24},
        {"Юпитер", 1.898e27},
        {"Марс", 6.42e23}
    };
    massDirectory["Луна"] = 7.35e22;

    std::cout << "Справочник масс (std::map, по алфавиту):\n";
    for (const auto& [name, mass] : massDirectory) {
        std::cout << "  " << name << ": " << mass << " кг\n";
    }

    // std::span: передаём весь array и его первые 2 элемента
    std::vector<Distance> customDists{Distance{100}, Distance{250}, Distance{500}};
    std::cout << "Сумма всех внутренних орбит (array -> span): " << TotalDistance(INNER_ORBITS) << "\n";
    std::cout << "Сумма первых двух орбит (subspan): " << TotalDistance(std::span{INNER_ORBITS}.first(2)) << "\n";
    std::cout << "Сумма дистанций из вектора (vector -> span): " << TotalDistance(customDists) << "\n";

    // ---------------------------------------------------------
    // 2. АЛГОРИТМЫ И ЛЯМБДЫ
    // ---------------------------------------------------------
    std::cout << "\n=== 2. Алгоритмы STL и лямбда-функции ===\n";

    // std::ranges::sort: сортировка по массе по возрастанию
    std::ranges::sort(systemFund, [](const auto& a, const auto& b) {
        return a->GetMass() < b->GetMass();
    });
    std::cout << "Отсортировано по массе (от меньшего к большему):\n";
    std::ranges::for_each(systemFund, [](const auto& b) {
        std::cout << "  " << b->GetName() << " (" << b->GetMass() << " кг)\n";
    });

    // std::ranges::min_element и max_element
    auto [minBody, maxBody] = std::ranges::minmax_element(systemFund, [](const auto& a, const auto& b) {
        return a->GetOrbitRadius() < b->GetOrbitRadius();
    });
    std::cout << "Минимальная орбита: " << (*minBody)->GetName() << "\n";
    std::cout << "Максимальная орбита: " << (*maxBody)->GetName() << "\n";

    // std::ranges::find (в списке очереди) и find_if (в векторе тел)
    if (auto it = std::ranges::find(simQueue, "Фобос"); it != simQueue.end()) {
        std::cout << "В очереди найден: " << *it << "\n";
    }
    auto heavyIt = std::ranges::find_if(systemFund, [](const auto& b) {
        return b->GetMass() > 1e26;
    });
    if (heavyIt != systemFund.end()) {
        std::cout << "Первый газовый гигант (>1e26 кг): " << (*heavyIt)->GetName() << "\n";
    }

    // std::ranges::any_of: проверка наличия сверхмассивных тел
    bool hasGiant = std::ranges::any_of(systemFund, [](const auto& b) {
        return b->GetMass() > 1e27;
    });
    std::cout << "Есть ли в системе гигант > 1e27 кг: " << std::boolalpha << hasGiant << "\n";

    // std::ranges::copy и copy_if (копируем невладеющие указатели const BaseCelestialBody*)
    std::vector<const BaseCelestialBody*> allPointers;
    std::ranges::transform(systemFund, std::back_inserter(allPointers), [](const auto& ptr) {
        return ptr.get();
    });

    std::vector<const BaseCelestialBody*> planetsOnly;
    std::ranges::copy_if(allPointers, std::back_inserter(planetsOnly), [](const BaseCelestialBody* b) {
        return b->GetMass() > 1e23;
    });
    std::cout << "Скопировано крупных тел (copy_if): " << planetsOnly.size() << "\n";

    // std::ranges::transform: получаем список названий в верхнем регистре / с префиксом
    std::vector<std::string> labels;
    std::ranges::transform(systemFund, std::back_inserter(labels), [](const auto& b) {
        return "[" + b->GetName() + "]";
    });

    // std::views::filter и std::views::transform (ленивые представления без копирования)
    std::cout << "Ленивый конвейер (views::filter + transform) — тела с орбитой > 1e8 км:\n";
    auto distantNames = systemFund
        | std::views::filter([](const auto& b) { return b->GetOrbitRadius() > 1e8; })
        | std::views::transform([](const auto& b) { return b->GetName(); });

    for (const auto& name : distantNames) {
        std::cout << "  -> " << name << "\n";
    }

    // std::remove + erase и std::erase_if
    // 1) Классическая идиома remove + erase на std::vector<Distance>
    auto removedRange = std::ranges::remove(customDists, Distance{250});
    customDists.erase(removedRange.begin(), removedRange.end());
    std::cout << "После remove + erase в customDists осталось элементов: " << customDists.size() << "\n";

    // 2) C++20 std::erase_if для удаления мелких тел (< 1e20 кг, например Фобос)
    std::erase_if(systemFund, [](const auto& b) {
        return b->GetMass() < 1e20;
    });
    std::cout << "После erase_if(< 1e20 кг) в фонде осталось тел: " << systemFund.size() << "\n";

    // ---------------------------------------------------------
    // 3. STD::VARIANT И STD::VISIT
    // ---------------------------------------------------------
    std::cout << "\n=== 3. std::variant и std::visit (Журнал событий) ===\n";

    std::vector<SimEvent> eventLog{
        BodyCreatedEvent{"Земля", "Планета"},
        OrbitWarningEvent{"Меркурий", Distance{45'000'000}},
        CollisionEvent{"Астероид-1", "Фобос", 4.2e15}
    };

    for (const auto& ev : eventLog) {
        std::visit(Overloaded{
            [](const BodyCreatedEvent& e) {
                std::cout << "[СОЗДАНИЕ] Добавлено тело: " << e.name << " (" << e.type << ")\n";
            },
            [](const OrbitWarningEvent& e) {
                std::cout << "[ТРЕВОГА] Планета " << e.planetName << " слишком близко: " << e.currentDistance << "\n";
            },
            [](const CollisionEvent& e) {
                std::cout << "[СТОЛКНОВЕНИЕ] " << e.bodyA << " и " << e.bodyB 
                          << ", энергия: " << e.energyReleased << " Дж\n";
            }
        }, ev);
    }

    // ---------------------------------------------------------
    // 4. ЗАХВАТ ПЕРЕМЕННЫХ И [this]
    // ---------------------------------------------------------
    std::cout << "\n=== 4. Захват переменных по значению, по ссылке и [this] ===\n";

    double massThreshold = 1e24;
    auto countByVal = [massThreshold](const auto& b) { return b->GetMass() > massThreshold; };
    auto countByRef = [&massThreshold](const auto& b) { return b->GetMass() > massThreshold; };

    massThreshold = 1e26; // Меняем порог ПОСЛЕ создания лямбд

    std::cout << "Захват по значению [massThreshold] (видит старое 1e24): " 
              << std::ranges::count_if(systemFund, countByVal) << "\n";
    std::cout << "Захват по ссылке [&massThreshold] (видит новое 1e26): " 
              << std::ranges::count_if(systemFund, countByRef) << "\n";

    // Демонстрация захвата [this] в методе класса Planet
    Planet earth("Земля-Тест", 5.97e24, 1.5e8, sun, standardPolicy);
    earth.AddSatellite("Луна", 7.35e22, 384400.0);      // > 1% массы Земли
    earth.AddSatellite("Микроспутник", 1e10, 50000.0);  // < 1% массы Земли
    std::cout << "Крупных спутников Земли (>1% от массы планеты, захват [this]): " 
              << earth.CountHeavySatellites(0.01) << "\n";

    // ---------------------------------------------------------
    // 5. STD::FUNCTION В ПОЛЕ ОБЪЕКТА
    // ---------------------------------------------------------
    std::cout << "\n=== 5. std::function в поле (Динамическая смена скорости) ===\n";
    std::cout << "Текущая скорость Земли: " << earth.GetOrbitSpeed() << " ед/с\n";
    // Заменяем поведение лямбдой (например, кеплеровская зависимость или ускорение в 3 раза)
    earth.SetPolicy([](double radius) { return 1.5e8 / radius * 2.5; });
    std::cout << "Новая скорость Земли после SetPolicy(lambda): " << earth.GetOrbitSpeed() << " ед/с\n";
    // ---------------------------------------------------------
    // 6. ОБОБЩЁННАЯ ЛЯМБДА (C++20)
    // ---------------------------------------------------------
    std::cout << "\n=== 6. Обобщённая лямбда (auto) ===\n";
    auto printSequence = [](std::string_view title, const auto& container) {
    std::cout << title << ": ";
    for (const auto& item : container) {
    std::cout << item << " | ";
    }
    std::cout << "\n";
    };
    printSequence("Очередь (std::list)", simQueue);
    printSequence("Метки (std::vector)", labels);
    printSequence("Эталонные орбиты (std::array)", INNER_ORBITS);
    return 0;
}