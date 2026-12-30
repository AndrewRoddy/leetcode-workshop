# 1324. Print Words Vertically

**Link:** https://leetcode.com/problems/print-words-vertically/  
**Difficulty:** Medium  
**Topics:** Array, String, Simulation

## Question
Write the words of `s` as columns, side by side, then return each row as a string. Use spaces where a word is too short to reach, but leave out any spaces at the end of a row.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "HOW ARE YOU"` | `["HAY","ORO","WEU"]` |  |
| `s = "TO BE OR NOT TO BE"` | `["TBONTB","OEROOE","   T"]` | Only NOT has a third letter |
| `s = "CONTEST IS COMING"` | `["CIC","OSO","N M","T I","E N","S G","T"]` |  |

## Constraints
- `1 <= s.length <= 200`
- `s` only contains uppercase English letters and spaces
- There is one space between words
