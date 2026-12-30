struct Bank {
    // fields here
}

impl Bank {
    fn new(balance: Vec<i64>) -> Self {
        // code here
        Self {}
    }

    fn transfer(&mut self, account1: i32, account2: i32, money: i64) -> bool {
        // code here
        false
    }

    fn deposit(&mut self, account: i32, money: i64) -> bool {
        // code here
        false
    }

    fn withdraw(&mut self, account: i32, money: i64) -> bool {
        // code here
        false
    }
}

fn main() {
    let mut bank = Bank::new(vec![10, 100, 20, 50, 30]);
    println!("{}", bank.withdraw(3, 10));
    println!("{}", bank.transfer(5, 1, 20));
    println!("{}", bank.deposit(5, 20));
    println!("{}", bank.transfer(3, 4, 15));
    println!("{}", bank.withdraw(10, 50));
}

#[cfg(test)]
mod tests;
