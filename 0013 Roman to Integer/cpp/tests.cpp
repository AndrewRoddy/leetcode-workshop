#include <cassert>
#include <iostream>
#include <string>
#include <utility>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Builds the numeral for a number, so every answer can be checked
std::string toRoman(int num) {
    std::vector<std::pair<int, std::string>> symbols = {
        {1000, "M"}, {900, "CM"}, {500, "D"}, {400, "CD"},
        {100, "C"}, {90, "XC"}, {50, "L"}, {40, "XL"},
        {10, "X"}, {9, "IX"}, {5, "V"}, {4, "IV"}, {1, "I"},
    };
    std::string out;
    for (auto& symbol : symbols) {
        while (num >= symbol.first) {
            out += symbol.second;
            num -= symbol.first;
        }
    }
    return out;
}

int main() {
    Solution test;

    assert(test.romanToInt("III") == 3);
    assert(test.romanToInt("V") == 5);
    assert(test.romanToInt("LVIII") == 58);
    assert(test.romanToInt("MCMXCIV") == 1994);

    // 1 to 3999 is every input LeetCode allows
    for (int num = 1; num <= 3999; ++num) {
        assert(test.romanToInt(toRoman(num)) == num);
    }

    std::cout << "All tests passed!" << std::endl;
}
