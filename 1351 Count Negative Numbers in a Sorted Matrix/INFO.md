# 1351. Count Negative Numbers in a Sorted Matrix

**Link:** https://leetcode.com/problems/count-negative-numbers-in-a-sorted-matrix/  
**Difficulty:** Easy  
**Topics:** Array, Binary Search, Matrix

## Question
Every row and every column of the matrix `grid` is sorted from largest to smallest (repeats are allowed). Return how many negative numbers it has.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `grid = [[4,3,2,-1],[3,2,1,-1],[1,1,-1,-2],[-1,-1,-2,-3]]` | `8` | 1 + 1 + 2 + 4 negatives |
| `grid = [[3,2],[1,0]]` | `0` | 0 isn't negative |

## Constraints
- `m == grid.length`, `n == grid[i].length`
- `1 <= m, n <= 100`
- `-100 <= grid[i][j] <= 100`

**Follow up:** can it be done in `O(n + m)`?
