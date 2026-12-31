# This is a database of all of my leetcode problems and solutions
**The reason for logging the problems here is:**
1. I get to program offline
2. I can mess around with the code a bit more
3. I can log my improvements and overall progress easier

**File Structure**
 - Every problem has its own folder in the repo root, named by number and title
 - Inside is a folder per language, e.g. `0001 Two Sum/cpp/main.cpp`
 - Solutions are updated in place, older attempts are in the git history
 - `INFO.md` has the question, link, difficulty and topics

**Running the tests**
 - `uv run main.py` tests every question and opens the results in the browser
 - It also updates `PROGRESS.md`, a plain text version of the results, when every question is run in every language
 - Add `--cpp`, `--python`, `--rust`, `--dotnet` or `--typescript` to only run that language
 - Add `--q 2` to only run the 2nd easiest question, or any other position in `src/difficulty.txt`. The questions before and after it show as just their numbers
 - Add `--slow` on a slow computer, like a VM on a phone. Each test gets 5 times as long, and they run one at a time
 - `uv run main.py --clean` just deletes the build files of every question to save space, without running anything. The next run makes them again
 - `uv run main.py --reset` turns every solution back into a blank starter, after asking. Add `--q 2` or a language to only reset those. The old solutions are copied to `src/backups` first
 - `uv run main.py --random` just prints a random language, without running anything
 - `src/difficulty.txt` sets the order, so add new questions there

**Running one question**

Run these inside the language's folder, e.g. `0001 Two Sum/python`

| Language | Run your code | Run the tests |
| --- | --- | --- |
| C++ | `g++ -std=c++20 main.cpp -o main.exe; ./main.exe` | `g++ -std=c++20 tests.cpp -o tests.exe; ./tests.exe` |
| Python | `uv run main.py` | `uv run pytest` |
| Rust | `cargo run` | `cargo test` |
| C# | `dotnet run` | `dotnet test` |
| TypeScript | `npm start` | `npm test` |

 - `0001 Two Sum/cpp` only has tests, because its `main.cpp` has no `main()`
 - For TypeScript, `npm run typecheck` finds type mistakes, which the tests don't. Run `npm install` once first
