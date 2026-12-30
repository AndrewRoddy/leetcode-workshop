# 39. Combination Sum

**Link:** https://leetcode.com/problems/combination-sum/  
**Difficulty:** Medium  
**Topics:** Array, Backtracking

## Question
Return every combination of numbers from `candidates` that adds up to `target`. Each number can be used as many times as you like. Two combinations are the same if they use the same numbers the same number of times, so don't repeat those. Any order is accepted.

## Examples
| Input | Output |
| --- | --- |
| `candidates = [2,3,6,7], target = 7` | `[[2,2,3],[7]]` |
| `candidates = [2,3,5], target = 8` | `[[2,2,2,2],[2,3,3],[3,5]]` |
| `candidates = [2], target = 1` | `[]` |

## Constraints
- `1 <= candidates.length <= 30`
- `2 <= candidates[i] <= 40`
- Every candidate is different
- `1 <= target <= 40`
