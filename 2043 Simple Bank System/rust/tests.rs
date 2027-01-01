use crate::Bank;

#[test]
fn examples() {
    let mut bank = Bank::new(vec![10, 100, 20, 50, 30]);
    assert_eq!(bank.withdraw(3, 10), true);
    assert_eq!(bank.transfer(5, 1, 20), true);
    assert_eq!(bank.deposit(5, 20), true);
    assert_eq!(bank.transfer(3, 4, 15), false);
    assert_eq!(bank.withdraw(10, 50), false);
}

#[test]
fn failed_transfer_changes_nothing() {
    let mut bank = Bank::new(vec![5, 0]);
    assert_eq!(bank.transfer(1, 3, 5), false);
    assert_eq!(bank.withdraw(1, 5), true); // Still has all 5
    assert_eq!(bank.withdraw(1, 1), false);
    assert_eq!(bank.withdraw(1, 0), true);
}

#[test]
fn huge_amounts() {
    let mut bank = Bank::new(vec![1000000000000]);
    assert_eq!(bank.deposit(1, 1000000000000), true);
    assert_eq!(bank.withdraw(1, 2000000000000), true);
    assert_eq!(bank.withdraw(1, 1), false);
}

#[test]
fn same_account() {
    let mut bank = Bank::new(vec![10, 100]);
    assert_eq!(bank.transfer(1, 1, 10), true); // To itself, so nothing changes
    assert_eq!(bank.withdraw(1, 11), false);
    assert_eq!(bank.withdraw(1, 10), true);
    assert_eq!(bank.transfer(1, 1, 1), false); // Empty now
}

#[test]
fn missing_accounts() {
    let mut bank = Bank::new(vec![10, 100]);
    assert_eq!(bank.deposit(3, 5), false); // Just past the last account
    assert_eq!(bank.transfer(3, 1, 0), false);
    assert_eq!(bank.transfer(1, 2, 11), false);
    assert_eq!(bank.withdraw(2, 101), false); // The failed transfer didn't add anything
    assert_eq!(bank.withdraw(2, 100), true); // The last account
}
