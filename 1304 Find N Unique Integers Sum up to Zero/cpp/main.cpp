#include <vector>
#include <iostream>
#include <cassert>

#include <cmath>

class Solution {
public:
    std::vector<int> sumZero(int n) {

        std::vector<int> vec;
        int start = std::round(n/3) * -1;
        int total = -1;

        for (int i=0; i<n; ++i) {
            vec.push_back(start+i);
        }

        while (total != 0) {
            total = 0;
            for (int i=0; i<vec.size(); ++i) {
                total += vec[i];
            }
            if (total > 0) {
                vec[0] -= total;
            } else if (total < 0) {
                vec[vec.size()-1] += total;
            }
        }

        return vec;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

bool isZero(std::vector<int> vec) {
    int total = 0;
    for (int i=0; i<vec.size(); ++i) {
        total += vec[i];
    }   
    if (total == 0) return true;
    return false;
}

int main() {
    Solution test;
    
    assert(isZero(test.sumZero(5)));

    assert(isZero(test.sumZero(3)));

    assert(isZero(test.sumZero(1)));

    std::cout << std::endl << "All tests passed!" << std::endl << std::endl;
}
#endif
