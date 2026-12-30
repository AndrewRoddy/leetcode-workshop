# 695. Max Area of Island

**Link:** https://leetcode.com/problems/max-area-of-island/  
**Difficulty:** Medium  
**Topics:** Array, Depth-First Search, Breadth-First Search, Union Find, Matrix

## Question
In `grid`, `1` is land and `0` is water. An island is a group of land cells that touch up, down, left or right (not diagonally). Return the number of cells in the biggest island, or `0` if there aren't any.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `grid = [[1,1,0],[0,1,0],[0,0,1]]` | `3` | The corner cell only touches diagonally, so it doesn't count |
| `grid = [[0,0,0,0,0,0,0,0]]` | `0` |  |

## Constraints
- `m == grid.length`, `n == grid[i].length`
- `1 <= m, n <= 50`
- `grid[i][j]` is `0` or `1`
