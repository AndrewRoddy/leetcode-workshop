# 1833. Maximum Ice Cream Bars

**Link:** https://leetcode.com/problems/maximum-ice-cream-bars/  
**Difficulty:** Medium  
**Topics:** Array, Greedy, Sorting, Counting Sort

## Question
`costs[i]` is the price of ice cream bar `i`, and you have `coins` to spend. Return the most bars you can buy, in any order.

LeetCode asks you to solve this with counting sort.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `costs = [1,3,2,4,1], coins = 7` | `4` | 1 + 3 + 2 + 1 = 7 |
| `costs = [10,6,8,7,7,8], coins = 5` | `0` |  |
| `costs = [1,6,3,1,2,5], coins = 20` | `6` | All of them cost 18 |

## Constraints
- `1 <= costs.length <= 10^5`
- `1 <= costs[i] <= 10^5`
- `1 <= coins <= 10^8`
