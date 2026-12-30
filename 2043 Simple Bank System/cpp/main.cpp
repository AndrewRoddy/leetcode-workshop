#include <iostream>
#include <vector>

class Bank {
public:
    Bank(std::vector<long long>& balance) {
        // code here
    }

    bool transfer(int account1, int account2, long long money) {
        // code here
        return false;
    }

    bool deposit(int account, long long money) {
        // code here
        return false;
    }

    bool withdraw(int account, long long money) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    std::vector<long long> balance = {10, 100, 20, 50, 30};
    Bank bank(balance);
    std::cout << std::boolalpha << bank.withdraw(3, 10) << std::endl;
    std::cout << std::boolalpha << bank.transfer(5, 1, 20) << std::endl;
    std::cout << std::boolalpha << bank.deposit(5, 20) << std::endl;
    std::cout << std::boolalpha << bank.transfer(3, 4, 15) << std::endl;
    std::cout << std::boolalpha << bank.withdraw(10, 50) << std::endl;
}
#endif
