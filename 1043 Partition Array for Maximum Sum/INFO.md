# 1043. Partition Array for Maximum Sum

**Link:** https://leetcode.com/problems/partition-array-for-maximum-sum/  
**Difficulty:** Medium  
**Topics:** Array, Dynamic Programming

## Question
Cut the array `arr` into sections that are each at most `k` long. Then change every number in a section to the largest number in that section. Return the largest sum the array can have afterwards.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `arr = [1,15,7,9,2,5,10], k = 3` | `84` | `[1,15,7]`, `[9]`, `[2,5,10]` becomes `[15,15,15,9,10,10,10]` |
| `arr = [1,4,1,5,7,3,6,1,9,9,3], k = 4` | `83` |  |
| `arr = [1], k = 1` | `1` |  |

## Constraints
- `1 <= arr.length <= 500`
- `0 <= arr[i] <= 10^9`
- `1 <= k <= arr.length`
- The answer fits in a 32-bit integer
