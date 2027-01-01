#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// mergeTriplets needs variables to reference, so this lets us pass values directly
bool run(std::vector<std::vector<int>> triplets, std::vector<int> target) {
    Solution test;
    return test.mergeTriplets(triplets, target);
}

int main() {
    assert(run({{2, 5, 3}, {1, 8, 4}, {1, 7, 5}}, {2, 7, 5}) == true);
    assert(run({{3, 4, 5}, {4, 5, 6}}, {3, 2, 5}) == false);
    assert(run({{2, 5, 3}, {2, 3, 4}, {1, 2, 5}, {5, 2, 3}}, {5, 5, 5}) == true);

    assert(run({{1, 2, 3}}, {1, 2, 3}) == true); // Already there
    assert(run({{1, 2, 3}}, {3, 2, 1}) == false);
    assert(run({{5, 1, 9}, {1, 5, 1}, {1, 1, 5}}, {5, 5, 5}) == false); // The only 5 in front comes with a 9

    assert(run({{1, 1, 1}, {5, 1, 1}, {1, 5, 1}}, {5, 5, 1}) == true);
    assert(run({{3, 5, 1}, {10, 5, 7}}, {3, 5, 7}) == false); // The only 7 comes with a 10
    assert(run({{2, 2, 2}}, {1, 1, 1}) == false);

    { // Biggest
        // 100,000 triplets, the most LeetCode allows
        std::vector<std::vector<int>> triplets;
        for (int i = 0; i < 100000; ++i) triplets.push_back({1, 1, i % 999 + 1});
        assert(run(triplets, {1, 1, 999}) == true);
    }

    { // Biggest no match
        std::vector<std::vector<int>> triplets;
        for (int i = 0; i < 100000; ++i) triplets.push_back({1, 1, i % 999 + 1});
        assert(run(triplets, {2, 1, 999}) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
