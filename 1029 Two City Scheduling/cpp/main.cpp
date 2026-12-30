#include <iostream>
#include <vector>

class Solution {
public:
    int twoCitySchedCost(std::vector<std::vector<int>>& costs) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> costs = {{10, 20}, {30, 200}, {400, 50}, {30, 20}};
    std::cout << test.twoCitySchedCost(costs) << std::endl;
}
#endif
