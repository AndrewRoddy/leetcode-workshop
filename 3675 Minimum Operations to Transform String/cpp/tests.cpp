#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.minOperations("yz") == 2);
    assert(test.minOperations("a") == 0);
    assert(test.minOperations("aaaaaaaaaa") == 0);
    assert(test.minOperations("z") == 1);
    assert(test.minOperations("b") == 25);
    assert(test.minOperations("zab") == 25); // Smallest letter isn't first
    assert(test.minOperations("abcz") == 25);

    assert(test.minOperations("az") == 1);
    assert(test.minOperations("mz") == 14);
    assert(test.minOperations("zzzzb") == 25); // Smallest letter at the end

    { // Biggest
        // 500,000 letters, the most LeetCode allows. Only the last one isn't an a
        std::string s;
        s.append(499999, 'a');
        s += "b";
        assert(test.minOperations(s) == 25);
    }

    std::cout << "All tests passed!" << std::endl;
}
