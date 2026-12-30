# 216. Combination Sum III

**Link:** https://leetcode.com/problems/combination-sum-iii/  
**Difficulty:** Medium  
**Topics:** Array, Backtracking

## Question
Return every group of `k` different numbers from `1` to `9` that adds up to `n`, in any order. Don't repeat a group.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `k = 3, n = 7` | `[[1,2,4]]` |  |
| `k = 3, n = 9` | `[[1,2,6],[1,3,5],[2,3,4]]` |  |
| `k = 4, n = 1` | `[]` | The smallest sum is 1 + 2 + 3 + 4 = 10 |

## Constraints
- `2 <= k <= 9`
- `1 <= n <= 60`
