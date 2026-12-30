# 1227. Airplane Seat Assignment Probability

**Link:** https://leetcode.com/problems/airplane-seat-assignment-probability/  
**Difficulty:** Medium  
**Topics:** Math, Dynamic Programming, Brainteaser, Probability and Statistics

## Question
`n` passengers board a plane with `n` seats, in order, and passenger `i` has a ticket for seat `i`. The first passenger lost their ticket and picks a random seat. Everyone after that takes their own seat if it's free, or a random free seat if it isn't.

Return the probability that the last passenger gets their own seat. Answers within `10^-5` of the right one are accepted.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `n = 1` | `1.0` | The only seat is the right one |
| `n = 2` | `0.5` | It depends on which seat the first person picks |

## Constraints
- `1 <= n <= 10^5`
