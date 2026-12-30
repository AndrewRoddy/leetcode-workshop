# 592. Fraction Addition and Subtraction

**Link:** https://leetcode.com/problems/fraction-addition-and-subtraction/  
**Difficulty:** Medium  
**Topics:** Math, String, Simulation

## Question
The string `expression` adds and subtracts fractions, like `"1/3-1/2"`. Return the answer as a fraction in lowest terms. If it is a whole number, write it over 1, so `2` is `"2/1"`.

## Examples
| Input | Output |
| --- | --- |
| `expression = "-1/2+1/2"` | `"0/1"` |
| `expression = "-1/2+1/2+1/3"` | `"1/3"` |
| `expression = "1/3-1/2"` | `"-1/6"` |

## Constraints
- `expression` only contains `0` to `9`, `/`, `+` and `-`
- If the first fraction is positive, it has no `+`
- Tops and bottoms are from 1 to 10, in lowest terms
- There are 1 to 10 fractions
- The top and bottom of the answer fit in a 32-bit integer
