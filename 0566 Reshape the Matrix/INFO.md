# 566. Reshape the Matrix

**Link:** https://leetcode.com/problems/reshape-the-matrix/  
**Difficulty:** Easy  
**Topics:** Array, Matrix, Simulation

## Question
Rearrange the matrix `mat` into one with `r` rows and `c` columns. Fill it row by row, reading the original row by row.

If the numbers don't fit exactly, return the original matrix.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `mat = [[1,2],[3,4]], r = 1, c = 4` | `[[1,2,3,4]]` |  |
| `mat = [[1,2],[3,4]], r = 2, c = 4` | `[[1,2],[3,4]]` | 4 numbers can't fill 8 spots |

## Constraints
- `m == mat.length`, `n == mat[i].length`
- `1 <= m, n <= 100`
- `-1000 <= mat[i][j] <= 1000`
- `1 <= r, c <= 300`
