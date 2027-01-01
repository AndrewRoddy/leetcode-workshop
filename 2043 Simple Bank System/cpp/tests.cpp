#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    { // Examples
        std::vector<long long> balance = {10, 100, 20, 50, 30};
        Bank bank(balance);
        assert(bank.withdraw(3, 10) == true);
        assert(bank.transfer(5, 1, 20) == true);
        assert(bank.deposit(5, 20) == true);
        assert(bank.transfer(3, 4, 15) == false);
        assert(bank.withdraw(10, 50) == false);
    }

    { // Failed transfer changes nothing
        std::vector<long long> balance = {5, 0};
        Bank bank(balance);
        assert(bank.transfer(1, 3, 5) == false);
        assert(bank.withdraw(1, 5) == true); // Still has all 5
        assert(bank.withdraw(1, 1) == false);
        assert(bank.withdraw(1, 0) == true);
    }

    { // Huge amounts
        std::vector<long long> balance = {1000000000000};
        Bank bank(balance);
        assert(bank.deposit(1, 1000000000000) == true);
        assert(bank.withdraw(1, 2000000000000) == true);
        assert(bank.withdraw(1, 1) == false);
    }

    { // Same account
        std::vector<long long> balance = {10, 100};
        Bank bank(balance);
        assert(bank.transfer(1, 1, 10) == true); // To itself, so nothing changes
        assert(bank.withdraw(1, 11) == false);
        assert(bank.withdraw(1, 10) == true);
        assert(bank.transfer(1, 1, 1) == false); // Empty now
    }

    { // Missing accounts
        std::vector<long long> balance = {10, 100};
        Bank bank(balance);
        assert(bank.deposit(3, 5) == false); // Just past the last account
        assert(bank.transfer(3, 1, 0) == false);
        assert(bank.transfer(1, 2, 11) == false);
        assert(bank.withdraw(2, 101) == false); // The failed transfer didn't add anything
        assert(bank.withdraw(2, 100) == true); // The last account
    }

    std::cout << "All tests passed!" << std::endl;
}
