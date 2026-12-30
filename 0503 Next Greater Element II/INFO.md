# 503. Next Greater Element II

**Link:** https://leetcode.com/problems/next-greater-element-ii/  
**Difficulty:** Medium  
**Topics:** Array, Stack, Monotonic Stack

## Question
The array `nums` is a circle, so after the last number you go back to the first. For each number, find the first larger number after it, going around the circle if you need to. Return them all in an array, with `-1` where there isn't one.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `nums = [1,2,1]` | `[2,-1,2]` | The last 1 goes around to find the 2 |
| `nums = [1,2,3,4,3]` | `[2,3,4,-1,4]` |  |

## Constraints
- `1 <= nums.length <= 10^4`
- `-10^9 <= nums[i] <= 10^9`
