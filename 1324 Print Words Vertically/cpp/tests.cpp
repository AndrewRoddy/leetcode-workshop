#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.printVertically("HOW ARE YOU") == std::vector<std::string>{"HAY", "ORO", "WEU"}));
    assert((test.printVertically("TO BE OR NOT TO BE") == std::vector<std::string>{"TBONTB", "OEROOE", "   T"}));
    assert((test.printVertically("CONTEST IS COMING") == std::vector<std::string>{"CIC", "OSO", "N M", "T I", "E N", "S G", "T"}));

    assert((test.printVertically("A") == std::vector<std::string>{"A"}));
    assert((test.printVertically("HELLO") == std::vector<std::string>{"H", "E", "L", "L", "O"}));
    assert((test.printVertically("A BC DEF") == std::vector<std::string>{"ABD", " CE", "  F"}));

    std::cout << "All tests passed!" << std::endl;
}
