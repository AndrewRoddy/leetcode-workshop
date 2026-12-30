# 983. Minimum Cost For Tickets

**Link:** https://leetcode.com/problems/minimum-cost-for-tickets/  
**Difficulty:** Medium  
**Topics:** Array, Dynamic Programming

## Question
`days` lists the days of the year, from `1` to `365`, when you will take the train. You can buy three kinds of pass:

- A 1-day pass for `costs[0]`
- A 7-day pass for `costs[1]`
- A 30-day pass for `costs[2]`

A pass works for that many days in a row, so a 7-day pass from day 2 covers days 2 to 8. Return the lowest cost to cover every day in `days`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `days = [1,4,6,7,8,20], costs = [2,7,15]` | `11` | A 1-day pass for day 1, a 7-day pass from day 3, and a 1-day pass for day 20 |
| `days = [1,2,3,4,5,6,7,8,9,10,30,31], costs = [2,7,15]` | `17` | A 30-day pass from day 1 and a 1-day pass for day 31 |

## Constraints
- `1 <= days.length <= 365`
- `1 <= days[i] <= 365`, from earliest to latest
- `costs.length == 3`
- `1 <= costs[i] <= 1000`
