from main import Bank


def test_examples():
    bank = Bank([10, 100, 20, 50, 30])
    assert bank.withdraw(3, 10) is True
    assert bank.transfer(5, 1, 20) is True
    assert bank.deposit(5, 20) is True
    assert bank.transfer(3, 4, 15) is False
    assert bank.withdraw(10, 50) is False


def test_failed_transfer_changes_nothing():
    bank = Bank([5, 0])
    assert bank.transfer(1, 3, 5) is False
    assert bank.withdraw(1, 5) is True  # Still has all 5
    assert bank.withdraw(1, 1) is False
    assert bank.withdraw(1, 0) is True


def test_huge_amounts():
    bank = Bank([1000000000000])
    assert bank.deposit(1, 1000000000000) is True
    assert bank.withdraw(1, 2000000000000) is True
    assert bank.withdraw(1, 1) is False


def test_same_account():
    bank = Bank([10, 100])
    assert bank.transfer(1, 1, 10) is True  # To itself, so nothing changes
    assert bank.withdraw(1, 11) is False
    assert bank.withdraw(1, 10) is True
    assert bank.transfer(1, 1, 1) is False  # Empty now


def test_missing_accounts():
    bank = Bank([10, 100])
    assert bank.deposit(3, 5) is False  # Just past the last account
    assert bank.transfer(3, 1, 0) is False
    assert bank.transfer(1, 2, 11) is False
    assert bank.withdraw(2, 101) is False  # The failed transfer didn't add anything
    assert bank.withdraw(2, 100) is True  # The last account
