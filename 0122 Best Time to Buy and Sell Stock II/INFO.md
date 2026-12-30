# 122. Best Time to Buy and Sell Stock II

**Link:** https://leetcode.com/problems/best-time-to-buy-and-sell-stock-ii/  
**Difficulty:** Medium  
**Topics:** Array, Dynamic Programming, Greedy

## Question
`prices[i]` is the price of a stock on day `i`. You can buy and sell as many times as you like, even on the same day, but you can only hold one share at a time. Return the most profit you can make.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `prices = [7,1,5,3,6,4]` | `7` | (5 - 1) + (6 - 3) |
| `prices = [1,2,3,4,5]` | `4` | Buy at 1, sell at 5 |
| `prices = [7,6,4,3,1]` | `0` | Never buy |

## Constraints
- `1 <= prices.length <= 3 * 10^4`
- `0 <= prices[i] <= 10^4`
