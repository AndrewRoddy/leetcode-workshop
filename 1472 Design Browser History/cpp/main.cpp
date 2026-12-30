#include <iostream>
#include <string>

class BrowserHistory {
public:
    BrowserHistory(std::string homepage) {
        // code here
    }

    void visit(std::string url) {
        // code here
    }

    std::string back(int steps) {
        // code here
        return "";
    }

    std::string forward(int steps) {
        // code here
        return "";
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    BrowserHistory history("leetcode.com");
    history.visit("google.com");
    history.visit("facebook.com");
    history.visit("youtube.com");
    std::cout << history.back(1) << std::endl;
    std::cout << history.back(1) << std::endl;
    std::cout << history.forward(1) << std::endl;
    history.visit("linkedin.com");
    std::cout << history.forward(2) << std::endl;
    std::cout << history.back(2) << std::endl;
    std::cout << history.back(7) << std::endl;
}
#endif
