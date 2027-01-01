#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// numUniqueEmails needs variables to reference, so this lets us pass values directly
int run(std::vector<std::string> emails) {
    Solution test;
    return test.numUniqueEmails(emails);
}

int main() {
    assert(run({"test.email+alex@leetcode.com", "test.e.mail+bob.cathy@leetcode.com", "testemail+david@lee.tcode.com"}) == 2);
    assert(run({"a@leetcode.com", "b@leetcode.com", "c@leetcode.com"}) == 3);

    assert(run({"a@x.com"}) == 1);
    assert(run({"a.b@x.com", "ab@x.com", "a.b+c@x.com"}) == 1);
    assert(run({"ab@x.y.com", "ab@xy.com"}) == 2); // Dots matter in the domain
    assert(run({"a+b+c@x.com", "a+d@x.com"}) == 1);

    assert(run({"a.b.c@x.com", "abc@x.com"}) == 1); // More than one dot
    assert(run({"ab@c.com", "a@bc.com"}) == 2); // The @ is in a different place
    assert(run({"a+b.c@x.com", "a+@x.com", "a@x.com"}) == 1);

    std::cout << "All tests passed!" << std::endl;
}
