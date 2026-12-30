#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    { // Examples
        BrowserHistory history("leetcode.com");
        history.visit("google.com");
        history.visit("facebook.com");
        history.visit("youtube.com");
        assert(history.back(1) == "facebook.com");
        assert(history.back(1) == "google.com");
        assert(history.forward(1) == "facebook.com");
        history.visit("linkedin.com");
        assert(history.forward(2) == "linkedin.com");
        assert(history.back(2) == "google.com");
        assert(history.back(7) == "leetcode.com");
    }

    { // Never leaves home
        BrowserHistory history("a.com");
        assert(history.back(5) == "a.com");
        assert(history.forward(5) == "a.com");
    }

    { // Visit after going back
        BrowserHistory history("a.com");
        history.visit("b.com");
        history.visit("c.com");
        assert(history.back(2) == "a.com");
        history.visit("d.com");
        assert(history.forward(1) == "d.com");
        assert(history.back(1) == "a.com");
        assert(history.forward(9) == "d.com"); // b.com and c.com are gone
    }

    std::cout << "All tests passed!" << std::endl;
}
