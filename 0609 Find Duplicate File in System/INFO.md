# 609. Find Duplicate File in System

**Link:** https://leetcode.com/problems/find-duplicate-file-in-system/  
**Difficulty:** Medium  
**Topics:** Array, Hash Table, String

## Question
Each string in `paths` describes one folder and the files in it, like this:

`"root/a 1.txt(abcd) 2.txt(efgh)"`

That means the folder `root/a` has `1.txt`, containing `abcd`, and `2.txt`, containing `efgh`.

Find the files with the same content. Return a list of groups, where each group has the full paths (like `root/a/1.txt`) of at least two files that match. Any order is accepted.

## Examples
| Input | Output |
| --- | --- |
| `paths = ["root/a 1.txt(abcd) 2.txt(efgh)","root/c 3.txt(abcd)","root/c/d 4.txt(efgh)","root 4.txt(efgh)"]` | `[["root/a/2.txt","root/c/d/4.txt","root/4.txt"],["root/a/1.txt","root/c/3.txt"]]` |
| `paths = ["root/a 1.txt(abcd) 2.txt(efgh)","root/c 3.txt(abcd)","root/c/d 4.txt(efgh)"]` | `[["root/a/2.txt","root/c/d/4.txt"],["root/a/1.txt","root/c/3.txt"]]` |

## Constraints
- `1 <= paths.length <= 2 * 10^4`
- `1 <= paths[i].length <= 3000`
- Names and contents only have letters, digits, `/`, `.`, `(`, `)` and spaces as shown
- No two files in a folder share a name, and no folder is repeated

**Follow up:** how would you do it with real files, if some were very large?
