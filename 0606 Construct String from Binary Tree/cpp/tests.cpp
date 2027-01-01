#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.tree2str(makeTree({1, 2, 3, 4})) == "1(2(4))(3)");
    assert(test.tree2str(makeTree({1, 2, 3, null, 4})) == "1(2()(4))(3)");

    assert(test.tree2str(makeTree({5})) == "5");
    assert(test.tree2str(makeTree({-1, null, -2})) == "-1()(-2)");
    assert(test.tree2str(makeTree({1, 2})) == "1(2)");

    assert(test.tree2str(makeTree({0, null, 0})) == "0()(0)"); // A 0 still counts as a node
    assert(test.tree2str(makeTree({1, 2, 3, 4, 5, 6, 7})) == "1(2(4)(5))(3(6)(7))");

    { // Long chain
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(0);
            values.push_back(null);
        }
        std::string expected;
        for (int i = 0; i < 999; ++i) expected += "0(";
        expected += "0";
        expected.append(999, ')');
        assert(test.tree2str(makeTree(values)) == expected);
    }

    std::cout << "All tests passed!" << std::endl;
}
