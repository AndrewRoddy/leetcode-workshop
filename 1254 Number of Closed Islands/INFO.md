# 1254. Number of Closed Islands

**Link:** https://leetcode.com/problems/number-of-closed-islands/  
**Difficulty:** Medium  
**Topics:** Array, Depth-First Search, Breadth-First Search, Union Find, Matrix

## Question
In `grid`, `0` is land and `1` is water. An island is a group of land cells that touch up, down, left or right. It is closed if none of its cells are on the edge of the grid, so it has water all around it. Return the number of closed islands.

Watch out: most island questions use `1` for land.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `grid = [[0,0,1,0,0],[0,1,0,1,0],[0,1,1,1,0]]` | `1` |  |
| `grid = [[1,1,1,1,1,1,1],[1,0,0,0,0,0,1],[1,0,1,1,1,0,1],[1,0,1,0,1,0,1],[1,0,1,1,1,0,1],[1,0,0,0,0,0,1],[1,1,1,1,1,1,1]]` | `2` | A ring, and one cell inside it |

## Constraints
- `1 <= grid.length, grid[0].length <= 100`
- `grid[i][j]` is `0` or `1`
