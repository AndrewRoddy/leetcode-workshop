#include <algorithm>
#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// The answer can be in any order, so sort before comparing
template <typename T>
std::vector<T> sorted(std::vector<T> items) {
    std::sort(items.begin(), items.end());
    return items;
}

// intersect needs variables to reference, so this lets us pass values directly
std::vector<int> run(std::vector<int> nums1, std::vector<int> nums2) {
    Solution test;
    return test.intersect(nums1, nums2);
}

int main() {
    assert((sorted(run({1, 2, 2, 1}, {2, 2})) == sorted(std::vector<int>{2, 2})));
    assert((sorted(run({4, 9, 5}, {9, 4, 9, 8, 4})) == sorted(std::vector<int>{4, 9})));

    assert((sorted(run({1}, {2})) == sorted(std::vector<int>{})));
    assert((sorted(run({3}, {3})) == sorted(std::vector<int>{3})));
    assert((sorted(run({1, 1, 1}, {1, 1})) == sorted(std::vector<int>{1, 1})));
    assert((sorted(run({10, 2, 10}, {10, 10, 2})) == sorted(std::vector<int>{2, 10, 10})));

    std::cout << "All tests passed!" << std::endl;
}
