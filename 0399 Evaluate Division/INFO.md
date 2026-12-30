# 399. Evaluate Division

**Link:** https://leetcode.com/problems/evaluate-division/  
**Difficulty:** Medium  
**Topics:** Array, String, Depth-First Search, Breadth-First Search, Union Find, Graph, Shortest Path

## Question
Each letter or word here stands for a number you don't know. `equations[i] = [a, b]` and `values[i]` mean that `a / b = values[i]`.

Each `[c, d]` in `queries` asks for `c / d`. Return every answer in order, with `-1.0` when there's no way to work it out. That includes anything that never shows up in `equations`, even divided by itself. Answers within `10^-5` of the right one are accepted.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `equations = [["a","b"],["b","c"]], values = [2.0,3.0], queries = [["a","c"],["b","a"],["a","e"],["a","a"],["x","x"]]` | `[6.0,0.5,-1.0,1.0,-1.0]` | `a / c` is 2 * 3, and `b / a` is 1 / 2. There is no `e` or `x` |
| `equations = [["a","b"],["b","c"],["bc","cd"]], values = [1.5,2.5,5.0], queries = [["a","c"],["c","b"],["bc","cd"],["cd","bc"]]` | `[3.75,0.4,5.0,0.2]` | `bc` is one name, not `b` times `c` |
| `equations = [["a","b"]], values = [0.5], queries = [["a","b"],["b","a"],["a","c"],["x","y"]]` | `[0.5,2.0,-1.0,-1.0]` |  |

## Constraints
- `1 <= equations.length == values.length <= 20`
- `1 <= queries.length <= 20`
- Names have 1 to 5 lowercase letters or digits
- `0.0 < values[i] <= 20.0`
- The equations never contradict each other or divide by 0
