# 35. Search Insert Position

**Link:** https://leetcode.com/problems/search-insert-position/  
**Difficulty:** Easy  
**Topics:** Array, Binary Search

## Question
Given a sorted array `nums` with no repeats and a number `target`, return the index of `target`. If it isn't there, return the index where it would go to keep the array sorted.

The solution has to run in `O(log n)`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `nums = [1,3,5,6], target = 5` | `2` |  |
| `nums = [1,3,5,6], target = 2` | `1` | Between the 1 and the 3 |
| `nums = [1,3,5,6], target = 7` | `4` | At the end |

## Constraints
- `1 <= nums.length <= 10^4`
- `-10^4 <= nums[i], target <= 10^4`
- `nums` has no repeats and goes from smallest to largest
