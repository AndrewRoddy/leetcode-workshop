# 973. K Closest Points to Origin

**Link:** https://leetcode.com/problems/k-closest-points-to-origin/  
**Difficulty:** Medium  
**Topics:** Array, Math, Divide and Conquer, Geometry, Sorting, Heap (Priority Queue), Quickselect

## Question
Each `[x, y]` in `points` is a point on a graph. Return the `k` points closest to `[0, 0]`, in any order. Distance is measured in a straight line: `sqrt(x^2 + y^2)`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `points = [[1,3],[-2,2]], k = 1` | `[[-2,2]]` | `sqrt(8)` is less than `sqrt(10)` |
| `points = [[3,3],[5,-1],[-2,4]], k = 2` | `[[3,3],[-2,4]]` |  |

## Constraints
- `1 <= k <= points.length <= 10^4`
- `-10^4 <= x, y <= 10^4`
- There's only one right answer, apart from the order
