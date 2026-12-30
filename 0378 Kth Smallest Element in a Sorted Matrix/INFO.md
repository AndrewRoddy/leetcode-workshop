# 378. Kth Smallest Element in a Sorted Matrix

**Link:** https://leetcode.com/problems/kth-smallest-element-in-a-sorted-matrix/  
**Difficulty:** Medium  
**Topics:** Array, Binary Search, Sorting, Heap (Priority Queue), Matrix

## Question
Every row and column of the `n x n` matrix `matrix` is sorted from smallest to largest. Return the `k`th smallest number in it, counting from 1. Repeats count separately, so in `1, 1, 2` the 2nd smallest is `1`.

The solution has to use less than `O(n^2)` memory.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `matrix = [[1,5,9],[10,11,13],[12,13,15]], k = 8` | `13` | In order: 1, 5, 9, 10, 11, 12, 13, 13, 15 |
| `matrix = [[-5]], k = 1` | `-5` |  |

## Constraints
- `n == matrix.length == matrix[i].length`
- `1 <= n <= 300`
- `-10^9 <= matrix[i][j] <= 10^9`
- `1 <= k <= n^2`
