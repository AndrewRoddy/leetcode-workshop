#include <cassert>
#include <cmath>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Decimals can be off by a tiny amount
bool isClose(std::vector<double> a, std::vector<double> b) {
    if (a.size() != b.size()) return false;
    for (size_t i = 0; i < a.size(); ++i) {
        if (std::abs(a[i] - b[i]) > 1e-5) return false;
    }
    return true;
}

// calcEquation needs variables to reference, so this lets us pass values directly
std::vector<double> run(std::vector<std::vector<std::string>> equations, std::vector<double> values, std::vector<std::vector<std::string>> queries) {
    Solution test;
    return test.calcEquation(equations, values, queries);
}

int main() {
    assert(isClose(run({{"a", "b"}, {"b", "c"}}, {2.0, 3.0}, {{"a", "c"}, {"b", "a"}, {"a", "e"}, {"a", "a"}, {"x", "x"}}), {6.0, 0.5, -1.0, 1.0, -1.0}));
    assert(isClose(run({{"a", "b"}, {"b", "c"}, {"bc", "cd"}}, {1.5, 2.5, 5.0}, {{"a", "c"}, {"c", "b"}, {"bc", "cd"}, {"cd", "bc"}}), {3.75, 0.4, 5.0, 0.2}));
    assert(isClose(run({{"a", "b"}}, {0.5}, {{"a", "b"}, {"b", "a"}, {"a", "c"}, {"x", "y"}}), {0.5, 2.0, -1.0, -1.0}));

    assert(isClose(run({{"a", "b"}, {"c", "d"}}, {2.0, 4.0}, {{"a", "d"}, {"d", "c"}}), {-1.0, 0.25})); // Two groups that never meet
    assert(isClose(run({{"a", "b"}, {"c", "b"}, {"c", "d"}}, {2.0, 4.0, 8.0}, {{"a", "d"}, {"d", "a"}}), {4.0, 0.25}));

    std::cout << "All tests passed!" << std::endl;
}
