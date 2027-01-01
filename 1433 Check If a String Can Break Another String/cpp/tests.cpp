#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.checkIfCanBreak("abc", "xya") == true);
    assert(test.checkIfCanBreak("abe", "acd") == false);
    assert(test.checkIfCanBreak("leetcodee", "interview") == true);

    assert(test.checkIfCanBreak("a", "a") == true);
    assert(test.checkIfCanBreak("z", "a") == true); // s1 breaks s2
    assert(test.checkIfCanBreak("az", "bb") == false);

    assert(test.checkIfCanBreak("yopumzgd", "pamntyya") == true);
    assert(test.checkIfCanBreak("qvzodmpcmcwi", "jyzhkdsmmlai") == false);
    assert(test.checkIfCanBreak("aab", "bba") == true); // s2 breaks s1
    assert(test.checkIfCanBreak("abz", "bcc") == false);

    { // Biggest
        // 100,000 letters, the most LeetCode allows
        std::string s1;
        for (int i = 0; i < 50000; ++i) s1 += "ba";
        std::string s2;
        for (int i = 0; i < 50000; ++i) s2 += "cb";
        assert(test.checkIfCanBreak(s1, s2) == true);
    }

    { // Biggest neither
        std::string s1;
        for (int i = 0; i < 50000; ++i) s1 += "az";
        std::string s2;
        s2.append(100000, 'b');
        assert(test.checkIfCanBreak(s1, s2) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
