#include <cassert>
#include <cmath>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Decimals can be off by a tiny amount
bool isClose(double a, double b) {
    return std::abs(a - b) < 1e-5;
}

int main() {
    { // Examples
        UndergroundSystem system;
        system.checkIn(45, "Leyton", 3);
        system.checkIn(32, "Paradise", 8);
        system.checkOut(45, "Waterloo", 15);
        system.checkOut(32, "Cambridge", 22);
        assert(isClose(system.getAverageTime("Paradise", "Cambridge"), 14.0));
        system.checkIn(10, "Leyton", 24);
        system.checkOut(10, "Waterloo", 38);
        assert(isClose(system.getAverageTime("Leyton", "Waterloo"), 13.0));
    }

    { // Decimals
        UndergroundSystem system;
        system.checkIn(1, "A", 1);
        system.checkOut(1, "B", 4);
        system.checkIn(1, "A", 5);
        system.checkOut(1, "B", 9);
        assert(isClose(system.getAverageTime("A", "B"), 3.5));
        system.checkIn(2, "A", 10);
        system.checkOut(2, "B", 13);
        assert(isClose(system.getAverageTime("A", "B"), 3.3333333333333335));
    }

    { // Both directions
        UndergroundSystem system;
        system.checkIn(1, "A", 1);
        system.checkOut(1, "B", 11);
        system.checkIn(1, "B", 20);
        system.checkOut(1, "A", 40);
        assert(isClose(system.getAverageTime("A", "B"), 10.0));
        assert(isClose(system.getAverageTime("B", "A"), 20.0));
    }

    std::cout << "All tests passed!" << std::endl;
}
