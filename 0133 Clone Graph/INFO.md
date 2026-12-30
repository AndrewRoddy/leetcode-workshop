# 133. Clone Graph

**Link:** https://leetcode.com/problems/clone-graph/  
**Difficulty:** Medium  
**Topics:** Hash Table, Depth-First Search, Breadth-First Search, Graph

## Question
Given a node in a connected graph, return a deep copy of the graph: all new nodes, with the same values, connected the same way. Each node has a value and a list of its neighbors, and connections go both ways.

LeetCode shows graphs as a list, where the first item has the neighbors of node 1, the second has the neighbors of node 2, and so on. You are always given node 1, and should return its copy.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `adjList = [[2,4],[1,3],[2,4],[1,3]]` | `[[2,4],[1,3],[2,4],[1,3]]` | Four nodes in a square |
| `adjList = [[]]` | `[[]]` | One node with no neighbors |
| `adjList = []` | `[]` | No nodes, so the input is `null` |

## Constraints
- The graph has 0 to 100 nodes
- `1 <= Node.val <= 100`
- Every value is different
- Nodes are never connected to themselves, and no connection is repeated
- Every node can be reached from the first
