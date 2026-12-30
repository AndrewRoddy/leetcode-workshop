# 802. Find Eventual Safe States

**Link:** https://leetcode.com/problems/find-eventual-safe-states/  
**Difficulty:** Medium  
**Topics:** Depth-First Search, Breadth-First Search, Graph, Topological Sort

## Question
`graph[i]` lists the nodes you can go to from node `i`, and edges only go one way. A node is a dead end if you can't go anywhere from it. A node is safe if every path from it ends at a dead end, so you can never get stuck in a loop.

Return every safe node, from smallest to largest.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `graph = [[1,2],[2,3],[5],[0],[5],[],[]]` | `[2,4,5,6]` | 0, 1 and 3 can loop forever |
| `graph = [[1,2,3,4],[1,2],[3,4],[0,4],[]]` | `[4]` |  |

## Constraints
- `n == graph.length`
- `1 <= n <= 10^4`
- `0 <= graph[i].length <= n`, sorted from smallest to largest
- A node can lead to itself
- At most `4 * 10^4` edges
