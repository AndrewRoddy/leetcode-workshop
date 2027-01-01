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

    assert((sorted(run({1, 2, 2, 3}, {2, 3, 3})) == sorted(std::vector<int>{2, 3})));

    { // Biggest
        // 1000 numbers each, the most LeetCode allows, in opposite orders
        std::vector<int> nums1;
        for (int i = 0; i < 1000; ++i) nums1.push_back(i);
        std::vector<int> nums2;
        for (int i = 0; i < 1000; ++i) nums2.push_back(999 - i);
        std::vector<int> expected;
        for (int i = 0; i < 1000; ++i) expected.push_back(i);
        assert((sorted(run(nums1, nums2)) == sorted(expected)));
    }

    { // Many repeats
        // 100 of each digit, and 50 of each digit up to 4
        std::vector<int> nums1;
        for (int i = 0; i < 1000; ++i) nums1.push_back(i % 10);
        std::vector<int> nums2;
        for (int i = 0; i < 250; ++i) nums2.push_back(i % 5);
        std::vector<int> expected;
        for (int i = 0; i < 250; ++i) expected.push_back(i / 50);
        assert((sorted(run(nums1, nums2)) == sorted(expected)));
    }

    std::cout << "All tests passed!" << std::endl;
}
