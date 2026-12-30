# 12. Integer to Roman

**Link:** https://leetcode.com/problems/integer-to-roman/  
**Difficulty:** Medium  
**Topics:** Hash Table, Math, String

## Question
Convert the integer `num` into a Roman numeral.

| Symbol | I | V | X | L | C | D | M |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **Value** | 1 | 5 | 10 | 50 | 100 | 500 | 1000 |

Write the thousands, then hundreds, then tens, then ones. Repeat a symbol up to 3 times, and use these instead of 4 in a row:

- 4 is `IV` and 9 is `IX`
- 40 is `XL` and 90 is `XC`
- 400 is `CD` and 900 is `CM`

This is the reverse of 13 Roman to Integer.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `num = 3749` | `"MMMDCCXLIX"` | 3000 + 700 + 40 + 9 |
| `num = 58` | `"LVIII"` | 50 + 8 |
| `num = 1994` | `"MCMXCIV"` | 1000 + 900 + 90 + 4 |

## Constraints
- `1 <= num <= 3999`
