#pragma once
#include "interfaces.hpp"
#include <vector>
#include <memory>
#include <string>
#include <string_view>
#include <concepts>
#include <utility>
#include <stdexcept>

namespace planetary {

// Концепт для каталога: тип должен наследовать IOrbitable (из ЛР5)
template <typename T>
concept OrbitableConcept = std::derived_from<T, IOrbitable>;

// Шаблонный класс
template <OrbitableConcept T>
class Catalog {
private:
    std::string m_name;
    std::vector<std::unique_ptr<T>> m_items;

public:
    explicit Catalog(std::string_view name) : m_name{name} {}

    // Нешаблонный метод
    void Add(std::unique_ptr<T> item) {
        m_items.push_back(std::move(item));
    }

    // Нешаблонные методы
    [[nodiscard]] std::size_t Size() const { return m_items.size(); }
    [[nodiscard]] const std::string& GetName() const { return m_name; }

    T& operator[](std::size_t index) {
        return *m_items.at(index); 
    }

    // Шаблонный метод (U - свой параметр)
    template <typename U>
    requires std::derived_from<U, T>
    void TakeAll(Catalog<U>& other) {
        for (auto& item : other.ReleaseAll()) {
            m_items.push_back(std::move(item));
        }
    }

    std::vector<std::unique_ptr<T>> ReleaseAll() {
        return std::exchange(m_items, {}); 
    }
};

// Концепт для чисел
template <typename T>
concept Numeric = std::integral<T> || std::floating_point<T>;

// Шаблонная функция с концептом
template <Numeric T>
[[nodiscard]] double Percent(T part, T whole) {
    if (whole == 0) {
        throw std::invalid_argument("Percent: whole == 0");
    }
    return 100.0 * static_cast<double>(part) / static_cast<double>(whole);
}

} // namespace planetary