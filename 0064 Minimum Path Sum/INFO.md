# 64. Minimum Path Sum

**Link:** https://leetcode.com/problems/minimum-path-sum/  
**Difficulty:** Medium  
**Topics:** Array, Dynamic Programming, Matrix

## Question
Go from the top left of `grid` to the bottom right, only moving right or down. Return the smallest possible sum of the numbers along the way, including both ends.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `grid = [[1,3,1],[1,5,1],[4,2,1]]` | `7` | 1 + 3 + 1 + 1 + 1 |
| `grid = [[1,2,3],[4,5,6]]` | `12` | 1 + 2 + 3 + 6 |

## Constraints
- `m == grid.length`, `n == grid[i].length`
- `1 <= m, n <= 200`
- `0 <= grid[i][j] <= 200`
