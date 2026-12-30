#include <cassert>
#include <iostream>
#include <set>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Any answer works as long as it is n unique integers that sum to zero
bool isValid(int n) {
    Solution test;
    std::vector<int> vec = test.sumZero(n);
    std::set<int> unique(vec.begin(), vec.end());

    int total = 0;
    for (int num : vec) total += num;

    return (int)vec.size() == n && (int)unique.size() == n && total == 0;
}

int main() {
    // 1 to 1000 is every input LeetCode allows
    for (int n = 1; n <= 1000; ++n) {
        assert(isValid(n));
    }

    std::cout << "All tests passed!" << std::endl;
}
