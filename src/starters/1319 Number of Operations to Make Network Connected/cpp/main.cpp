#include <iostream>
#include <vector>

class Solution {
public:
    int makeConnected(int n, std::vector<std::vector<int>>& connections) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> connections = {{0, 1}, {0, 2}, {1, 2}};
    std::cout << test.makeConnected(4, connections) << std::endl;
}
#endif
