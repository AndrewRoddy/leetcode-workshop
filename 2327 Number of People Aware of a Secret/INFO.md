# 2327. Number of People Aware of a Secret

**Link:** https://leetcode.com/problems/number-of-people-aware-of-a-secret/  
**Difficulty:** Medium  
**Topics:** Dynamic Programming, Queue, Simulation

## Question
One person learns a secret on day 1. After that, everyone who learns it follows the same rules:

- Starting `delay` days after learning it, they tell one new person every day
- `forget` days after learning it, they forget it, and can't share it that day or later

Return how many people know the secret at the end of day `n`, modulo `10^9 + 7`.

## Examples
**`n = 6, delay = 2, forget = 4` returns `5`**

| Day | What happens | People who know |
| --- | --- | --- |
| 1 | A learns the secret | 1 |
| 2 | Nothing | 1 |
| 3 | A tells B | 2 |
| 4 | A tells C | 3 |
| 5 | A forgets, B tells D | 3 |
| 6 | B tells E, C tells F | 5 |

**`n = 4, delay = 1, forget = 3` returns `6`**

| Day | What happens | People who know |
| --- | --- | --- |
| 1 | A learns the secret | 1 |
| 2 | A tells B | 2 |
| 3 | A and B tell C and D | 4 |
| 4 | A forgets, B, C and D tell 3 more people | 6 |

## Constraints
- `2 <= n <= 1000`
- `1 <= delay < forget <= n`
