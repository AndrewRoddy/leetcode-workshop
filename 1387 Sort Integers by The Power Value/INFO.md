# 1387. Sort Integers by The Power Value

**Link:** https://leetcode.com/problems/sort-integers-by-the-power-value/  
**Difficulty:** Medium  
**Topics:** Dynamic Programming, Memoization, Sorting

## Question
The power of `x` is how many steps it takes to reach `1`. In each step, halve `x` if it is even, or change it to `3 * x + 1` if it is odd.

Sort the numbers from `lo` to `hi` by power, smallest first. If two have the same power, the smaller number goes first. Return the `k`th number, counting from 1.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `lo = 12, hi = 15, k = 2` | `13` | The powers are 9, 9, 17, 17, so the order is 12, 13, 14, 15 |
| `lo = 7, hi = 11, k = 4` | `7` | The order is 8, 10, 11, 7, 9 |

## Constraints
- `1 <= lo <= hi <= 1000`
- `1 <= k <= hi - lo + 1`
- Every number here reaches 1, and every power fits in a 32-bit integer
