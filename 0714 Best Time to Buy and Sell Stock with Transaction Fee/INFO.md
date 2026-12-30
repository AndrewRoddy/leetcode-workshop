# 714. Best Time to Buy and Sell Stock with Transaction Fee

**Link:** https://leetcode.com/problems/best-time-to-buy-and-sell-stock-with-transaction-fee/  
**Difficulty:** Medium  
**Topics:** Array, Dynamic Programming, Greedy

## Question
`prices[i]` is the price of a stock on day `i`. You can buy and sell as many times as you like, but you can only hold one share at a time, and each buy and sell together costs `fee`. Return the most profit you can make.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `prices = [1,3,2,8,4,9], fee = 2` | `8` | (8 - 1 - 2) + (9 - 4 - 2) |
| `prices = [1,3,7,5,10,3], fee = 3` | `6` | 10 - 1 - 3 |

## Constraints
- `1 <= prices.length <= 5 * 10^4`
- `1 <= prices[i] < 5 * 10^4`
- `0 <= fee < 5 * 10^4`
