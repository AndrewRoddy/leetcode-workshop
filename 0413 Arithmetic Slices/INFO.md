# 413. Arithmetic Slices

**Link:** https://leetcode.com/problems/arithmetic-slices/  
**Difficulty:** Medium  
**Topics:** Array, Dynamic Programming, Sliding Window

## Question
A list of numbers is arithmetic if it has at least three numbers, and the difference from each one to the next is always the same. `[1,3,5,7]` and `[7,7,7]` both count.

Return how many sections of the array `nums` are arithmetic. A section is one or more numbers next to each other.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `nums = [1,2,3,4]` | `3` | `[1,2,3]`, `[2,3,4]` and `[1,2,3,4]` |
| `nums = [1]` | `0` |  |

## Constraints
- `1 <= nums.length <= 5000`
- `-1000 <= nums[i] <= 1000`
