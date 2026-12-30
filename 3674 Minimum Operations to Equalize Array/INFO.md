# 3674. Minimum Operations to Equalize Array

**Link:** https://leetcode.com/problems/minimum-operations-to-equalize-array/  
**Difficulty:** Easy  
**Topics:** Array, Bit Manipulation, Brainteaser

## Question
Given an integer array `nums`, return the fewest operations needed to make every element equal.

In one operation, pick any contiguous, non-empty section of the array and replace every element in it with the bitwise AND of that whole section.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `nums = [1,2]` | `1` | `1 AND 2 = 0`, so the array becomes `[0,0]` |
| `nums = [5,5,5]` | `0` | Already all equal |

## Constraints
- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 10^5`
