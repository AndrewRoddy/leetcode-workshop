# 797. All Paths From Source to Target

**Link:** https://leetcode.com/problems/all-paths-from-source-to-target/  
**Difficulty:** Medium  
**Topics:** Backtracking, Depth-First Search, Breadth-First Search, Graph

## Question
A graph has `n` nodes, numbered `0` to `n - 1`. Its edges only go one way, and there are no loops. `graph[i]` lists the nodes you can go to from node `i`.

Return every path from node `0` to node `n - 1`, in any order.

## Examples
| Input | Output |
| --- | --- |
| `graph = [[1,2],[3],[3],[]]` | `[[0,1,3],[0,2,3]]` |
| `graph = [[4,3,1],[3,2,4],[3],[4],[]]` | `[[0,4],[0,3,4],[0,1,3,4],[0,1,2,3,4],[0,1,4]]` |

## Constraints
- `n == graph.length`
- `2 <= n <= 15`
- `0 <= graph[i][j] < n`
- Nodes never lead to themselves, and `graph[i]` has no repeats
- The graph has no loops
