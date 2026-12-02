#include "base_celestial_body.hpp"
#include "planet.hpp"
#include "satellite.hpp"
#include "star.hpp"

#include <iostream>
#include <memory>
#include <string>
#include <vector>

using namespace planetary;

namespace {

std::string NormalizeName(const std::string& name)
{
    std::string result;
    for (char c : name) {
        if (c != ' ') {
            result += c;
        }
    }
    return result;
}

} // namespace

int main()
{
    std::cout << "========== Секция 1: порядок конструкторов/деструкторов ==========\n";
    {
        auto sun = std::make_shared<Star>("Sun", 1.989e30, 696340.0);
        Planet earth{"Earth", 5.97e24, 1.5e8, sun};
        earth.AddSatellite("Moon", 7.35e22, 384400.0);
        earth.Print();
        std::cout << "--- выходим из блока ---\n";
    }

    std::cout << "\n========== Секция 2: виртуальный деструктор ==========\n";
    {
        auto sun = std::make_shared<Star>("Sun2", 1.989e30, 696340.0);
        std::unique_ptr<BaseCelestialBody> item =
            std::make_unique<Planet>("Earth2", 5.97e24, 1.5e8, sun);
        item->Print();
        std::cout << "--- item.reset() через указатель на базу ---\n";
        item.reset();
    }

    std::cout << "\n========== Секция 3: поверхностная vs глубокая копия ==========\n";
    {
        auto sun = std::make_shared<Star>("Sun3", 1.989e30, 696340.0);
        Planet original{"Mars", 6.42e23, 2.28e8, sun};
        original.AddSatellite("Phobos", 1.07e16, 9376.0);
        original.AddSatellite("Deimos", 1.48e15, 23463.0);

        Planet copy = original; // глубокая копия: свои спутники, общая звезда
        std::cout << "Оригинал: "; original.Print();
        std::cout << "Копия:    "; copy.Print();
        std::cout << "Оригинал спутников: " << original.GetSatelliteCount()
                  << ", копия спутников: " << copy.GetSatelliteCount() << "\n";

        copy.AddSatellite("Extra", 1.0e15, 50000.0);
        std::cout << "После добавления спутника копии:\n";
        std::cout << "Оригинал спутников: " << original.GetSatelliteCount() << "\n";
        std::cout << "Копия спутников:    " << copy.GetSatelliteCount() << "\n";
    }

    std::cout << "\n========== Секция 4: клонирование через базу ==========\n";
    {
        auto sun = std::make_shared<Star>("Sun4", 1.989e30, 696340.0);
        std::vector<std::unique_ptr<BaseCelestialBody>> items;
        items.push_back(std::make_unique<Planet>("Jupiter", 1.9e27, 7.78e8, sun));
        items.push_back(std::make_unique<Satellite>("Io", 8.9e22, 421700.0));

        for (const auto& item : items) {
            auto twin = item->Clone();
            std::cout << "Клон: " << twin->Describe() << "\n";
        }
    }

    std::cout << "\n========== Секция 5: строки ==========\n";
    {
        std::string name = "  Mars  ";
        const std::string normalized = NormalizeName(name);
        std::cout << "Нормализовано: '" << normalized << "'\n";

        const std::size_t pos = normalized.find("ar");
        if (pos != std::string::npos) {
            std::cout << "Найдено 'ar' на позиции " << pos
                      << ", подстрока: '" << normalized.substr(pos, 2) << "'\n";
        }
        std::cout << "Сравнение с 'Mars': "
                  << (normalized == "Mars" ? "равно" : "не равно") << "\n";
    }

    std::cout << "\n========== Секция 6: this и передача объекта ==========\n";
    {
        auto sun = std::make_shared<Star>("Sun5", 1.989e30, 696340.0);
        Planet p{"Venus", 4.87e24, 1.08e8, sun};
        p.AddSatellite("Moon-V", 1.0e20, 100000.0);

        // передача *this другой объект
        sun->ReportBody(p);

        // самоприсваивание не ломает объект
        p = p;
        p.Print();
    }

    std::cout << "\n========== Секция 7: массив unique_ptr<BaseCelestialBody> ==========\n";
    {
        auto sun = std::make_shared<Star>("Sun6", 1.989e30, 696340.0);
        std::vector<std::unique_ptr<BaseCelestialBody>> bodies;
        bodies.push_back(std::make_unique<Planet>("Neptune", 1.0e26, 4.5e9, sun));
        bodies.push_back(std::make_unique<Satellite>("Triton", 2.1e22, 354759.0));

        for (const auto& body : bodies) {
            body->UpdatePosition(10.0);
            body->Print();
        }
    }

    std::cout << "\n========== Программа завершена ==========\n";
    return 0;
}