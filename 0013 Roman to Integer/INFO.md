# 13. Roman to Integer

**Link:** https://leetcode.com/problems/roman-to-integer/  
**Difficulty:** Easy  
**Topics:** Hash Table, Math, String

## Question
Convert a Roman numeral string `s` into an integer.

| Symbol | I | V | X | L | C | D | M |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **Value** | 1 | 5 | 10 | 50 | 100 | 500 | 1000 |

Symbols normally go from largest to smallest and get added together. When a smaller symbol comes right before a larger one, it is subtracted instead:

- `I` before `V` or `X` makes 4 or 9
- `X` before `L` or `C` makes 40 or 90
- `C` before `D` or `M` makes 400 or 900

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "III"` | `3` | 1 + 1 + 1 |
| `s = "LVIII"` | `58` | 50 + 5 + 3 |
| `s = "MCMXCIV"` | `1994` | 1000 + 900 + 90 + 4 |

## Constraints
- `1 <= s.length <= 15`
- `s` only contains `I`, `V`, `X`, `L`, `C`, `D` and `M`
- `s` is always a valid Roman numeral from 1 to 3999
