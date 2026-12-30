# 287. Find the Duplicate Number

**Link:** https://leetcode.com/problems/find-the-duplicate-number/  
**Difficulty:** Medium  
**Topics:** Array, Two Pointers, Binary Search, Bit Manipulation

## Question
The array `nums` has `n + 1` numbers, all from `1` to `n`. One number is repeated, two or more times, and no others are. Return it.

The solution can't change `nums`, and can only use a constant amount of extra space.

## Examples
| Input | Output |
| --- | --- |
| `nums = [1,3,4,2,2]` | `2` |
| `nums = [3,1,3,4,2]` | `3` |
| `nums = [3,3,3,3,3]` | `3` |

## Constraints
- `1 <= n <= 10^5`
- `nums.length == n + 1`
- `1 <= nums[i] <= n`
- Only one number is repeated

**Follow up:** can it be done in `O(n)` time?
