export class Bank {
    constructor(balance: number[]) {
        // code here
    }

    transfer(account1: number, account2: number, money: number): boolean {
        // code here
        return false;
    }

    deposit(account: number, money: number): boolean {
        // code here
        return false;
    }

    withdraw(account: number, money: number): boolean {
        // code here
        return false;
    }
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const bank = new Bank([10, 100, 20, 50, 30]);
    console.log(bank.withdraw(3, 10));
    console.log(bank.transfer(5, 1, 20));
    console.log(bank.deposit(5, 20));
    console.log(bank.transfer(3, 4, 15));
    console.log(bank.withdraw(10, 50));
}
