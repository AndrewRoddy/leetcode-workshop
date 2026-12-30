# 1319. Number of Operations to Make Network Connected

**Link:** https://leetcode.com/problems/number-of-operations-to-make-network-connected/  
**Difficulty:** Medium  
**Topics:** Depth-First Search, Breadth-First Search, Union Find, Graph

## Question
There are `n` computers, numbered `0` to `n - 1`. Each `[a, b]` in `connections` is a cable between computers `a` and `b`.

In one operation, you can unplug a cable and use it to connect any two computers that aren't directly connected. Return the fewest operations needed so that every computer can reach every other one, or `-1` if it isn't possible.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `n = 4, connections = [[0,1],[0,2],[1,2]]` | `1` | Move the cable between 1 and 2 so it connects 1 and 3 |
| `n = 6, connections = [[0,1],[0,2],[0,3],[1,2],[1,3]]` | `2` |  |
| `n = 6, connections = [[0,1],[0,2],[0,3],[1,2]]` | `-1` | 4 cables can't connect 6 computers |

## Constraints
- `1 <= n <= 10^5`
- `1 <= connections.length <= 10^5`
- `0 <= a, b < n`, and `a != b`
- No connection is repeated
