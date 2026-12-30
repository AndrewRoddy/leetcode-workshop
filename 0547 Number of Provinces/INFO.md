# 547. Number of Provinces

**Link:** https://leetcode.com/problems/number-of-provinces/  
**Difficulty:** Medium  
**Topics:** Depth-First Search, Breadth-First Search, Union Find, Graph

## Question
`isConnected[i][j]` is `1` if there is a road between cities `i` and `j`, and `0` if not. A province is a group of cities that can all reach each other, directly or through other cities. Return the number of provinces.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `isConnected = [[1,1,0],[1,1,0],[0,0,1]]` | `2` | 0 and 1 are together, 2 is alone |
| `isConnected = [[1,0,0],[0,1,0],[0,0,1]]` | `3` |  |

## Constraints
- `n == isConnected.length == isConnected[i].length`
- `1 <= n <= 200`
- `isConnected[i][i] == 1`
- `isConnected[i][j] == isConnected[j][i]`
