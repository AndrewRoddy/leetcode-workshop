# 684. Redundant Connection

**Link:** https://leetcode.com/problems/redundant-connection/  
**Difficulty:** Medium  
**Topics:** Depth-First Search, Breadth-First Search, Union Find, Graph

## Question
A tree here is a graph where everything is connected and there are no loops. Someone took a tree with `n` nodes, numbered `1` to `n`, and added one extra edge between two of them. Each `[a, b]` in `edges` is an edge.

Return an edge that can be removed to make it a tree again. If there is more than one, return the one that comes last in `edges`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `edges = [[1,2],[1,3],[2,3]]` | `[2,3]` |  |
| `edges = [[1,2],[2,3],[3,4],[1,4],[1,5]]` | `[1,4]` | `[1,5]` has to stay, or 5 is cut off |

## Constraints
- `n == edges.length`
- `3 <= n <= 1000`
- `1 <= a < b <= n`
- No edge is repeated
- The graph is connected
