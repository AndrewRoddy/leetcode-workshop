# 1. Two Sum

**Link:** https://leetcode.com/problems/two-sum/  
**Difficulty:** Easy  
**Topics:** Array, Hash Table

## Question
Given an array `nums` and a number `target`, find the two elements that add up to `target` and return their indexes.

- There is always exactly one answer
- The same element can't be used twice
- The indexes can be returned in any order

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `nums = [2,7,11,15], target = 9` | `[0,1]` | 2 + 7 = 9 |
| `nums = [3,2,4], target = 6` | `[1,2]` | 2 + 4 = 6 |
| `nums = [3,3], target = 6` | `[0,1]` | 3 + 3 = 6 |

## Constraints
- `2 <= nums.length <= 10^4`
- `-10^9 <= nums[i] <= 10^9`
- `-10^9 <= target <= 10^9`

**Follow up:** can it be done faster than `O(n^2)`?
