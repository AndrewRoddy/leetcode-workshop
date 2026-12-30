#include <vector>
#include <iostream>
#include <cassert>

#include <cmath>

class Solution {
public:
    int peopleAwareOfSecret(int n, int delay, int forget) {
        std::vector<int> newers = {};
        newers.resize(n + 1);

        int knowers = 1;
        long long elgible = 0;
        int divisor = (int(std::pow(10, 9)) + 7);

        newers[1] = 1;

        // For every day
        for (int i = 2; i < n+1; ++i) {

            if (i - delay >= 0) {
                elgible += newers[i - delay];
            }

            if (i - forget >= 0) {
                elgible -= newers[i - forget];
            }

            newers[i] = elgible % divisor;
            knowers += newers[i];

            if (i - forget >= 0) {
                knowers -= newers[i - forget];
            }

            knowers = (knowers % divisor + divisor ) % divisor;
        }

        return knowers;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;

    //test here
    
    std::cout << std::endl << "All tests passed!" << std::endl << std::endl;
}
#endif
