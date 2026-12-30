#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.intToRoman(3749) == "MMMDCCXLIX");
    assert(test.intToRoman(58) == "LVIII");
    assert(test.intToRoman(1994) == "MCMXCIV");

    assert(test.intToRoman(1) == "I");
    assert(test.intToRoman(4) == "IV");
    assert(test.intToRoman(10) == "X");
    assert(test.intToRoman(444) == "CDXLIV");
    assert(test.intToRoman(3000) == "MMM");
    assert(test.intToRoman(3888) == "MMMDCCCLXXXVIII"); // The longest one
    assert(test.intToRoman(3999) == "MMMCMXCIX");

    std::cout << "All tests passed!" << std::endl;
}
