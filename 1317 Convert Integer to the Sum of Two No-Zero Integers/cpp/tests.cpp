#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Any answer works as long as both are positive, have no zeros, and sum to n
bool isValid(int n) {
    Solution test;
    std::vector<int> vec = test.getNoZeroIntegers(n);
    if (vec.size() != 2 || vec[0] <= 0 || vec[1] <= 0) return false;

    std::string digits = std::to_string(vec[0]) + std::to_string(vec[1]);
    return vec[0] + vec[1] == n && digits.find('0') == std::string::npos;
}

int main() {
    // 2 to 10000 is every input LeetCode allows
    for (int n = 2; n <= 10000; ++n) {
        assert(isValid(n));
    }

    std::cout << "All tests passed!" << std::endl;
}
