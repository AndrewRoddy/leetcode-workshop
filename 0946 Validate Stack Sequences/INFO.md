# 946. Validate Stack Sequences

**Link:** https://leetcode.com/problems/validate-stack-sequences/  
**Difficulty:** Medium  
**Topics:** Array, Stack, Simulation

## Question
Start with an empty stack. The numbers in `pushed` are pushed in that order, and you can pop whenever you want along the way. Return `true` if the numbers could come out in the order of `popped`, otherwise return `false`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `pushed = [1,2,3,4,5], popped = [4,5,3,2,1]` | `true` | Push 1 to 4, pop 4, push 5, then pop the rest |
| `pushed = [1,2,3,4,5], popped = [4,3,5,1,2]` | `false` | 1 can't come out before 2 |

## Constraints
- `1 <= pushed.length <= 1000`
- `0 <= pushed[i] <= 1000`
- Every number in `pushed` is different
- `popped` has the same numbers as `pushed`
