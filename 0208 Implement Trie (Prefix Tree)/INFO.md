# 208. Implement Trie (Prefix Tree)

**Link:** https://leetcode.com/problems/implement-trie-prefix-tree/  
**Difficulty:** Medium  
**Topics:** Hash Table, String, Design, Trie

## Question
A trie, or prefix tree, stores words one letter at a time, so words that start the same way share nodes. It's useful for things like autocomplete and spellcheck. Build one:

- `Trie()` starts it off empty
- `insert(word)` adds a word
- `search(word)` returns `true` if that exact word was added
- `startsWith(prefix)` returns `true` if any added word starts with `prefix`

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `insert("apple")` | |  |
| `search("apple")` | `true` |  |
| `search("app")` | `false` | Only the start of a word so far |
| `startsWith("app")` | `true` |  |
| `insert("app")` | |  |
| `search("app")` | `true` |  |

## Constraints
- `1 <= word.length, prefix.length <= 2000`
- Words only contain lowercase English letters
- At most `3 * 10^4` calls
