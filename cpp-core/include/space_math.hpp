#pragma once
#include <iostream>
#include <compare>
#include <iomanip>
#include <stdexcept>

namespace planetary {

class Distance {
private:
    long long m_meters{0};

public:
    Distance() = default;
    
    // Конструктор
    explicit Distance(long long km, int m = 0) : m_meters{km * 1000 + m} {}

    // Составное присваивание: +=
    Distance& operator+=(Distance other) {
        m_meters += other.m_meters;
        return *this;
    }

    // Составное присваивание: *= (добавлено по ТЗ)
    Distance& operator*=(int count) {
        m_meters *= count;
        return *this;
    }

    // Дружественные бинарные операторы
    friend Distance operator+(Distance left, Distance right) {
        left += right;
        return left;
    }

    friend Distance operator*(Distance dist, int count) {
        dist *= count;
        return dist;
    }
    
    // Чтобы работало и 3 * dist
    friend Distance operator*(int count, Distance dist) {
        return dist * count;
    }

    // Оператор сравнения (C++20)
    auto operator<=>(const Distance&) const = default;

    // Дружественная функция вывода
    friend std::ostream& operator<<(std::ostream& out, Distance dist) {
        out << dist.m_meters / 1000 << "," 
            << std::setw(3) << std::setfill('0') << dist.m_meters % 1000 
            << std::setfill(' ') << " км";
        return out;
    }
    
    [[nodiscard]] long long GetMeters() const { return m_meters; }
};

} // namespace planetary