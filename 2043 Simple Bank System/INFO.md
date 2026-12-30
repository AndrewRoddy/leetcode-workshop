# 2043. Simple Bank System

**Link:** https://leetcode.com/problems/simple-bank-system/  
**Difficulty:** Medium  
**Topics:** Array, Hash Table, Design, Simulation

## Question
Build the system for a bank with `n` accounts, numbered `1` to `n`.

- `Bank(balance)` sets up the accounts. Account `1` starts with `balance[0]`, and so on
- `transfer(account1, account2, money)` moves money from `account1` to `account2`
- `deposit(account, money)` adds money to an account
- `withdraw(account, money)` takes money out of an account

Each one returns `true` if it worked. If an account doesn't exist, or doesn't have enough money, return `false` and change nothing.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `Bank([10,100,20,50,30])` | |  |
| `withdraw(3, 10)` | `true` | Account 3 now has 10 |
| `transfer(5, 1, 20)` | `true` | Account 5 has 10, account 1 has 30 |
| `deposit(5, 20)` | `true` | Account 5 has 30 |
| `transfer(3, 4, 15)` | `false` | Account 3 only has 10 |
| `withdraw(10, 50)` | `false` | There's no account 10 |

## Constraints
- `n == balance.length`
- `1 <= n, account, account1, account2 <= 10^5`
- `0 <= balance[i], money <= 10^12`, which needs more than 32 bits
- At most `10^4` calls to each method
