#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// reconstructQueue needs variables to reference, so this lets us pass values directly
std::vector<std::vector<int>> run(std::vector<std::vector<int>> people) {
    Solution test;
    return test.reconstructQueue(people);
}

int main() {
    assert((run({{7, 0}, {4, 4}, {7, 1}, {5, 0}, {6, 1}, {5, 2}}) == std::vector<std::vector<int>>{{5, 0}, {7, 0}, {5, 2}, {6, 1}, {4, 4}, {7, 1}}));
    assert((run({{6, 0}, {5, 0}, {4, 0}, {3, 2}, {2, 2}, {1, 4}}) == std::vector<std::vector<int>>{{4, 0}, {5, 0}, {2, 2}, {3, 2}, {1, 4}, {6, 0}}));

    assert((run({{3, 0}}) == std::vector<std::vector<int>>{{3, 0}}));
    assert((run({{5, 1}, {5, 2}, {5, 0}}) == std::vector<std::vector<int>>{{5, 0}, {5, 1}, {5, 2}})); // All the same height
    assert((run({{1, 0}, {2, 0}}) == std::vector<std::vector<int>>{{1, 0}, {2, 0}}));

    assert((run({{2, 0}, {1, 1}}) == std::vector<std::vector<int>>{{2, 0}, {1, 1}}));
    assert((run({{9, 0}, {7, 0}, {1, 9}, {3, 0}, {2, 7}, {5, 3}, {6, 0}, {3, 4}, {6, 2}, {5, 2}}) == std::vector<std::vector<int>>{{3, 0}, {6, 0}, {7, 0}, {5, 2}, {3, 4}, {5, 3}, {6, 2}, {2, 7}, {9, 0}, {1, 9}}));

    { // Biggest
        // 2000 people, the most LeetCode allows. Nobody has anyone taller in front
        std::vector<std::vector<int>> people;
        for (int i = 0; i < 2000; ++i) people.push_back({2000 - i, 0});
        std::vector<std::vector<int>> expected;
        for (int i = 0; i < 2000; ++i) expected.push_back({i + 1, 0});
        assert((run(people) == expected));
    }

    { // Biggest same height
        std::vector<std::vector<int>> people;
        for (int i = 0; i < 2000; ++i) people.push_back({5, 1999 - i});
        std::vector<std::vector<int>> expected;
        for (int i = 0; i < 2000; ++i) expected.push_back({5, i});
        assert((run(people) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
