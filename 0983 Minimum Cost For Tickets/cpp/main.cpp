#include <iostream>
#include <vector>

class Solution {
public:
    int mincostTickets(std::vector<int>& days, std::vector<int>& costs) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> days = {1, 4, 6, 7, 8, 20};
    std::vector<int> costs = {2, 7, 15};
    std::cout << test.mincostTickets(days, costs) << std::endl;
}
#endif
