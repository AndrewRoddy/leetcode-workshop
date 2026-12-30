# 46. Permutations

**Link:** https://leetcode.com/problems/permutations/  
**Difficulty:** Medium  
**Topics:** Array, Backtracking

## Question
Return every possible ordering of the array `nums`, which has no repeats. The orderings can come back in any order.

## Examples
| Input | Output |
| --- | --- |
| `nums = [1,2,3]` | `[[1,2,3],[1,3,2],[2,1,3],[2,3,1],[3,1,2],[3,2,1]]` |
| `nums = [0,1]` | `[[0,1],[1,0]]` |
| `nums = [1]` | `[[1]]` |

## Constraints
- `1 <= nums.length <= 6`
- `-10 <= nums[i] <= 10`
- Every number is different
