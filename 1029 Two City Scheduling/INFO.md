# 1029. Two City Scheduling

**Link:** https://leetcode.com/problems/two-city-scheduling/  
**Difficulty:** Medium  
**Topics:** Array, Greedy, Sorting

## Question
A company is interviewing `2n` people, and flying `n` of them to city A and the other `n` to city B. Each `[a, b]` in `costs` is what it costs to fly that person to A or to B. Return the lowest total cost.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `costs = [[10,20],[30,200],[400,50],[30,20]]` | `110` | 10 + 30 for A, 50 + 20 for B |
| `costs = [[259,770],[448,54],[926,667],[184,139],[840,118],[577,469]]` | `1859` |  |

## Constraints
- `2 * n == costs.length`
- `2 <= costs.length <= 100`
- `costs.length` is even
- `1 <= a, b <= 1000`
