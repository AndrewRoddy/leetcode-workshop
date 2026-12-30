#include <iostream>
#include <vector>

class Solution {
public:
    int maxProfit(std::vector<int>& prices, int fee) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> prices = {1, 3, 2, 8, 4, 9};
    std::cout << test.maxProfit(prices, 2) << std::endl;
}
#endif
