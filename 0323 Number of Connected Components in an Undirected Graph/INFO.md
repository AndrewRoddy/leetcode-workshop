# 323. Number of Connected Components in an Undirected Graph

**Link:** https://leetcode.com/problems/number-of-connected-components-in-an-undirected-graph/  
**Difficulty:** Medium (Premium)  
**Topics:** Depth-First Search, Breadth-First Search, Union Find, Graph

## Question
A graph has `n` nodes, numbered `0` to `n - 1`. Each `[a, b]` in `edges` connects nodes `a` and `b`, in both directions. Return how many separate groups of connected nodes there are. A node with no edges is a group on its own.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `n = 5, edges = [[0,1],[1,2],[3,4]]` | `2` | 0-1-2 and 3-4 |
| `n = 5, edges = [[0,1],[1,2],[2,3],[3,4]]` | `1` |  |

## Constraints
- `1 <= n <= 2000`
- `1 <= edges.length <= 5000`
- `0 <= a <= b < n`, and `a != b`
- No edge is repeated
