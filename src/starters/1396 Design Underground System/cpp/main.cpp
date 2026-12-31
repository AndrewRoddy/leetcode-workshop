#include <iostream>
#include <string>

class UndergroundSystem {
public:
    UndergroundSystem() {
        // code here
    }

    void checkIn(int id, std::string stationName, int t) {
        // code here
    }

    void checkOut(int id, std::string stationName, int t) {
        // code here
    }

    double getAverageTime(std::string startStation, std::string endStation) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    UndergroundSystem system;
    system.checkIn(45, "Leyton", 3);
    system.checkIn(32, "Paradise", 8);
    system.checkOut(45, "Waterloo", 15);
    system.checkOut(32, "Cambridge", 22);
    std::cout << system.getAverageTime("Paradise", "Cambridge") << std::endl;
    system.checkIn(10, "Leyton", 24);
    system.checkOut(10, "Waterloo", 38);
    std::cout << system.getAverageTime("Leyton", "Waterloo") << std::endl;
}
#endif
