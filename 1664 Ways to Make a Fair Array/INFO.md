# 1664. Ways to Make a Fair Array

**Link:** https://leetcode.com/problems/ways-to-make-a-fair-array/  
**Difficulty:** Medium  
**Topics:** Array, Prefix Sum

## Question
An array is fair if the numbers at even indexes add up to the same as the numbers at odd indexes. Remove exactly one number from `nums`, which moves everything after it back by one index. Return how many of the indexes you could remove to leave a fair array.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `nums = [2,1,6,4]` | `1` | Removing index 1 leaves `[2,6,4]`, and 2 + 4 = 6 |
| `nums = [1,1,1]` | `3` | Removing any of them leaves `[1,1]` |
| `nums = [1,2,3]` | `0` |  |

## Constraints
- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^4`
