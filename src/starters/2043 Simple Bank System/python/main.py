def main():
    bank = Bank([10, 100, 20, 50, 30])
    print(bank.withdraw(3, 10))
    print(bank.transfer(5, 1, 20))
    print(bank.deposit(5, 20))
    print(bank.transfer(3, 4, 15))
    print(bank.withdraw(10, 50))


class Bank:
    def __init__(self, balance):
        """
        :type balance: List[int]
        """
        # code here
        pass

    def transfer(self, account1, account2, money):
        """
        :type account1: int
        :type account2: int
        :type money: int
        :rtype: bool
        """
        # code here
        return False

    def deposit(self, account, money):
        """
        :type account: int
        :type money: int
        :rtype: bool
        """
        # code here
        return False

    def withdraw(self, account, money):
        """
        :type account: int
        :type money: int
        :rtype: bool
        """
        # code here
        return False


if __name__ == "__main__":
    main()
