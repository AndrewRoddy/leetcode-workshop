"""Runs the tests for every question, then shows the results in the browser.

    uv run main.py             run everything and open the page
    uv run main.py --rust      only run one language, also --cpp and --python
    uv run main.py --q 2       only run the 2nd easiest question, or any other position in the list
    uv run main.py --slow      for slow computers, like a VM on a phone: more time per test, one at a time
    uv run main.py --no-open   run without opening the page
    uv run main.py --clean     just delete the build files of every question, without running anything
    uv run main.py --reset     turn solutions back into blank starters, after asking. Works with --q and languages
    uv run main.py --random    just print a random language, without running anything

Flags can be combined, like --cpp --rust --q 2 --no-open
Running every question in every language also updates PROGRESS.md
"""

import argparse
import json
import os
import random
import re
import shutil
import signal
import subprocess
import tempfile
import webbrowser
from collections import Counter
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime
from html import escape
from pathlib import Path
from string import Template
from threading import Lock

from rich.progress import BarColumn, MofNCompleteColumn, Progress, TextColumn

ROOT = Path(__file__).resolve().parent
SRC = ROOT / "src"
STARTERS = SRC / "starters"  # The blank version of every solution, used by --reset
BACKUPS = SRC / "backups"
PROGRESS = ROOT / "PROGRESS.md"
LABELS = ["Easy", "Medium", "Hard"]

COMPILE_SECONDS = 60
CPP_SECONDS = 10
PYTHON_SECONDS = 60  # Longer because uv may need to set up the environment
RUST_SECONDS = 60  # Includes compiling
TYPESCRIPT_SECONDS = 10
DOTNET_SECONDS = 120  # Includes compiling, and downloading xunit the first time
SLOW_TIMES = 5  # --slow multiplies all of the limits above by this

time_scale = 1  # Set by main()

TOOK_TOO_LONG = "Took longer than"
NOT_INSTALLED = "isn't installed or isn't on your PATH"


def run(command, folder, seconds):
    """Runs a command and returns (exit code, output). The code is None if it never finished."""
    seconds *= time_scale
    env = {k: v for k, v in os.environ.items() if k != "VIRTUAL_ENV"}
    try:
        process = subprocess.Popen(
            command, cwd=folder, env=env, stdin=subprocess.DEVNULL,
            stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
            text=True, encoding="utf-8", errors="replace",
            start_new_session=os.name != "nt",
        )
    except FileNotFoundError:
        return None, f"{command[0]} {NOT_INSTALLED}"

    try:
        output, _ = process.communicate(timeout=seconds)
        return process.returncode, output.strip()
    except subprocess.TimeoutExpired:
        # uv starts pytest as its own process, so stop the whole tree
        if os.name == "nt":
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
        else:
            os.killpg(process.pid, signal.SIGKILL)
        process.communicate()
        return None, f"{TOOK_TOO_LONG} {seconds} seconds"


def test_cpp(folder):
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as temp:
        exe = str(Path(temp) / "tests.exe")
        code, output = run(["g++", "-std=c++20", "tests.cpp", "-o", exe], folder, COMPILE_SECONDS)
        if code == 0:
            code, output = run([exe], folder, CPP_SECONDS)
    return code == 0, output


def test_python(folder):
    if (folder / "uv.lock").exists():
        command = ["uv", "run", "--frozen", "pytest", "-q", "tests.py"]
    else:
        command = ["uv", "run", "--no-project", "--with", "pytest", "pytest", "-q", "tests.py"]
    code, output = run(command, folder, PYTHON_SECONDS)
    return code == 0, output


def test_rust(folder):
    code, output = run(["cargo", "test", "--quiet"], folder, RUST_SECONDS)
    return code == 0, output


def test_dotnet(folder):
    # Without these, build processes can stay open in the background and leave run() waiting
    command = ["dotnet", "test", "--nologo", "-nodeReuse:false", "-p:UseSharedCompilation=false"]
    code, output = run(command, folder, DOTNET_SECONDS)
    return code == 0, output


def test_typescript(folder):
    # Same as npm test. Node runs TypeScript directly, so this works without npm install
    command = ["node", "--disable-warning=ExperimentalWarning", "--test", "tests.ts"]
    code, output = run(command, folder, TYPESCRIPT_SECONDS)
    return code == 0, output


# To add a language: folder name -> (name on the page, solution file, test file, how to test it)
LANGUAGES = {
    "cpp": ("C++", "main.cpp", "tests.cpp", test_cpp),
    "python": ("Python", "main.py", "tests.py", test_python),
    "rust": ("Rust", "main.rs", "tests.rs", test_rust),
    "dotnet": ("C#", "main.cs", "tests.cs", test_dotnet),
    "typescript": ("TypeScript", "main.ts", "tests.ts", test_typescript),
}

# What --clean deletes from each language folder. All of it is gitignored and made again when needed
BUILD_FOLDERS = {
    "python": [".venv", "__pycache__", ".pytest_cache"],
    "rust": ["target"],
    "dotnet": ["bin", "obj", "TestResults"],
    "typescript": ["node_modules"],
}

# Column names in PROGRESS.md, for languages with a long name
SHORT_NAMES = {"python": "Py", "rust": "Ru", "typescript": "TS"}


def find_questions():
    """Every root folder named like '0001 Two Sum' is a question"""
    questions = []
    for folder in ROOT.iterdir():
        match = re.fullmatch(r"(\d+) (.+)", folder.name)
        if not match or not folder.is_dir():
            continue

        info_file = folder / "INFO.md"
        info = info_file.read_text(encoding="utf-8") if info_file.exists() else ""
        difficulty = re.search(r"\*\*Difficulty:\*\*\s*(Easy|Medium|Hard)", info)
        link = re.search(r"\*\*Link:\*\*\s*(https://\S+)", info)
        questions.append({
            "number": int(match[1]),
            "title": match[2],
            "difficulty": difficulty[1] if difficulty else "Unknown",
            "link": link[1] if link else None,
            "folder": folder.name,
            "results": {},
        })
    return sort_questions(questions)


def sort_questions(questions):
    """Follows src/difficulty.txt, and fits in anything that isn't listed there"""
    text = (SRC / "difficulty.txt").read_text(encoding="utf-8")
    order = [int(n) for n in re.findall(r"^\s*(\d+)", text, re.MULTILINE)]

    ranked = sorted((q for q in questions if q["number"] in order), key=lambda q: order.index(q["number"]))
    unlisted = sorted((q for q in questions if q["number"] not in order), key=lambda q: q["number"])
    for question in unlisted:
        print(f"Note: {question['number']} {question['title']} isn't in src/difficulty.txt yet")
        level = LABELS.index(question["difficulty"]) if question["difficulty"] in LABELS else len(LABELS)
        easier = [i for i, q in enumerate(ranked) if q["difficulty"] in LABELS[:level + 1]]
        ranked.insert(easier[-1] + 1 if easier else 0, question)
    return ranked


def run_tests(questions, languages, workers):
    """Runs the tests with a progress bar per language. Their output is only saved to results.json"""
    def run_one(job):
        question, language = job
        _, _, tests, test = LANGUAGES[language]
        folder = ROOT / question["folder"] / language
        if (folder / tests).exists():
            passed, output = test(folder)
            status = "pass" if passed else "fail"
        else:
            status, output = "untested", ""
        question["results"][language] = {"status": status, "output": output}
        with lock:  # Tests finish on different threads
            counts[language][status] += 1
            progress.update(bars[language], advance=1, counts=describe(counts[language]))

    def describe(count):
        parts = [f"[green]{count['pass']} passed[/]"]
        if count["fail"]:
            parts.append(f"[red]{count['fail']} failed[/]")
        if count["untested"]:
            parts.append(f"[yellow]{count['untested']} without tests[/]")
        return "  ".join(parts)

    jobs = [
        (question, language)
        for question in questions
        for language in languages
        for _, solution, tests, _ in [LANGUAGES[language]]
        if any((ROOT / question["folder"] / language / file).exists() for file in (solution, tests))
    ]
    lock = Lock()
    totals = Counter(language for _, language in jobs)
    counts = {language: Counter() for language in totals}
    progress = Progress(
        TextColumn("{task.description}"), BarColumn(), MofNCompleteColumn(), TextColumn("{task.fields[counts]}"),
    )
    bars = {
        language: progress.add_task(LANGUAGES[language][0], total=totals[language], counts="")
        for language in languages if totals[language]
    }
    with progress, ThreadPoolExecutor(max_workers=workers) as pool:
        list(pool.map(run_one, jobs))  # list() so an error in a thread isn't hidden


def show_problems(questions):
    """Points out tests that never finished, because they look the same as wrong answers"""
    problems = Counter(
        (LANGUAGES[language][0], result["output"])
        for question in questions
        for language, result in question["results"].items()
        if result["output"].startswith(TOOK_TOO_LONG) or result["output"].endswith(NOT_INSTALLED)
    )
    if problems:
        print()
    for (name, problem), count in problems.items():
        print(f"{name}: {problem} ({count} {'question' if count == 1 else 'questions'})")
    if time_scale == 1 and any(problem.startswith(TOOK_TOO_LONG) for _, problem in problems):
        print("Add --slow to allow more time")


def language_scores(questions):
    """Lines like 'C++: 8 of 9 passing', counting only questions that have that language"""
    scores = []
    for language, (name, *_) in LANGUAGES.items():
        statuses = [q["results"][language]["status"] for q in questions if language in q["results"]]
        if statuses:
            scores.append(f"{name}: {statuses.count('pass')} of {len(statuses)} passing")
    return scores


def show_question(question, before, after):
    """Prints one question's results, between the numbers of the questions next to it"""
    marks = {"pass": "✓", "fail": "✗", "untested": "no tests"}
    results = [
        f"{name} {marks[question['results'][language]['status']]}"
        for language, (name, *_) in LANGUAGES.items() if language in question["results"]
    ]
    lines = [
        *(f"{q['number']:>4}" for q in before),
        "   ".join([f"{question['number']:>4}", question["title"], *results]),
        *(f"{q['number']:>4}" for q in after),
    ]
    print("\n" + "\n".join(lines))


def build_page(questions, time, before=(), after=()):
    """The questions before and after only show their number"""
    marks = {
        "pass": '<span class="pass" role="img" aria-label="Passing">&#10003;</span>',
        "fail": '<span class="fail" role="img" aria-label="Not passing">&#10007;</span>',
        "untested": '<span class="untested">No tests</span>',
    }
    used = [language for language in LANGUAGES if any(language in q["results"] for q in questions)]

    rows = []
    for q in questions:
        title = escape(q["title"])
        if q["link"]:
            title = f'<a href="{escape(q["link"])}">{title}</a>'
        cells = "".join(
            f'<td class="result">{marks[q["results"][language]["status"]] if language in q["results"] else ""}</td>'
            for language in used
        )
        rows.append(
            f'            <tr><td class="number">{q["number"]}</td>'
            f'<td>{title}</td><td>{q["difficulty"]}</td>{cells}</tr>'
        )

    def number_rows(neighbors):
        return [
            f'            <tr><td class="number">{q["number"]}</td><td colspan="{len(used) + 2}"></td></tr>'
            for q in neighbors
        ]

    rows = number_rows(before) + rows + number_rows(after)
    template = Template((SRC / "template.html").read_text(encoding="utf-8"))
    return template.substitute(
        scores="".join(f"<li>{score}</li>" for score in language_scores(questions)),
        time=f"{time:%B} {time.day}, {time.year} at {time:%H:%M}",
        columns="".join(f'<th class="result">{LANGUAGES[language][0]}</th>' for language in used),
        rows="\n".join(rows),
    )


def build_progress(questions, time):
    """The same results as the page, as a table that lines up when read as plain text"""
    marks = {"pass": "✓", "fail": "✗", "untested": "-"}
    used = [language for language in LANGUAGES if any(language in q["results"] for q in questions)]

    table = [["#", *(SHORT_NAMES.get(language, LANGUAGES[language][0]) for language in used)]]
    for q in questions:
        results = [marks[q["results"][language]["status"]] if language in q["results"] else "" for language in used]
        table.append([str(q["number"]), *results])

    widths = [max(3, *(len(cell) for cell in column)) for column in zip(*table)]
    table.insert(1, ["-" * width for width in widths])
    lines = ["| " + " | ".join(cell.ljust(width) for cell, width in zip(row, widths)) + " |" for row in table]

    scores = "\n".join(f"- {score}" for score in language_scores(questions))
    date = f"{time:%B} {time.day}, {time.year}"
    return f"# Leetcode Workshop\n\n{scores}\n\nEasiest first. Last run {date}.\n\n" + "\n".join(lines) + "\n"


def delete_build_files(questions):
    """Only looks inside question folders, so the root .venv running this is left alone"""
    def delete(folder):
        try:
            shutil.rmtree(folder)
            return True
        except OSError as error:
            print(f"Couldn't delete all of {folder}: {error}")
            return False

    folders = [
        folder
        for question in questions
        for language, names in BUILD_FOLDERS.items()
        for folder in (ROOT / question["folder"] / language / name for name in names)
        if folder.is_dir()
    ]
    print("Deleting build files...")
    with ThreadPoolExecutor(max_workers=4) as pool:
        deleted = sum(pool.map(delete, folders))
    print(f"Deleted {deleted} of {len(folders)} build folders")


def reset_solutions(questions, languages, everything):
    """Swaps solutions for their blank starters. Copies the old ones to src/backups first"""
    if not STARTERS.is_dir():
        raise SystemExit(f"Can't reset, because the blank starters aren't in {STARTERS}")

    changed, missing = [], []
    for question in questions:
        for language in languages:
            name, file, *_ = LANGUAGES[language]
            solution = ROOT / question["folder"] / language / file
            starter = STARTERS / question["folder"] / language / file
            if not solution.exists():
                continue
            if not starter.exists():
                missing.append(f"{question['number']} {question['title']} ({name})")
            elif solution.read_text(encoding="utf-8") != starter.read_text(encoding="utf-8"):
                changed.append((solution, starter, f"{question['number']} {question['title']} ({name})"))

    for label in missing:
        print(f"Skipping {label}, it has no blank starter")
    old_results = [file for file in (PROGRESS, SRC / "results.json", SRC / "index.html") if everything and file.exists()]
    if not changed and not old_results:
        print("Nothing to reset")
        return

    print("This will reset:")
    for *_, label in changed:
        print(f"  {label}")
    for file in old_results:
        print(f"  {file.relative_to(ROOT)} (deleted, the next full run makes it again)")
    try:
        answer = input('Type "reset" to continue: ')
    except EOFError:
        answer = ""
    if answer.strip().lower() != "reset":
        print("Cancelled, nothing was changed")
        return

    # Back up everything before changing anything
    backup = BACKUPS / f"{datetime.now():%Y-%m-%d %H-%M-%S-%f}"
    for file in [solution for solution, *_ in changed] + old_results:
        copy = backup / file.relative_to(ROOT)
        copy.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(file, copy)
    for solution, starter, _ in changed:
        shutil.copyfile(starter, solution)
    for file in old_results:
        file.unlink()
    print(f"Reset {len(changed)} {'solution' if len(changed) == 1 else 'solutions'}. The old files are in {backup}")


def question_position(text):
    """Only accepts whole numbers from 1 up, argparse shows the message for anything else"""
    if not text.isdecimal() or int(text) == 0:
        raise argparse.ArgumentTypeError(f"{text!r} should be a whole number, 1 or more")
    return int(text)


def read_flags():
    """Every language in LANGUAGES gets its own flag, and using none of them means all of them"""
    parser = argparse.ArgumentParser(
        description="Runs the tests for every question, then shows the results in the browser.",
        allow_abbrev=False,
    )
    for language, (name, *_) in LANGUAGES.items():
        parser.add_argument(f"--{language}", action="append_const", dest="languages", const=language,
                            help=f"only run {name}, can be combined with other languages")
    parser.add_argument("--q", type=question_position, metavar="N",
                        help="only run the Nth easiest question, following src/difficulty.txt")
    parser.add_argument("--slow", action="store_true",
                        help=f"allow {SLOW_TIMES} times as long and run one test at a time, for slow computers")
    parser.add_argument("--no-open", action="store_true", help="don't open the page")
    parser.add_argument("--clean", action="store_true",
                        help="just delete the build files of every question, without running anything")
    parser.add_argument("--reset", action="store_true",
                        help="turn solutions back into blank starters, after asking. Works with --q and languages")
    parser.add_argument("--random", action="store_true",
                        help="just print a random language, without running anything")
    flags = parser.parse_args()
    return flags


def main():
    global time_scale
    flags = read_flags()
    languages, position = flags.languages or list(LANGUAGES), flags.q
    if flags.clean:
        delete_build_files(find_questions())
        return
    if flags.random:
        print(LANGUAGES[random.choice(languages)][0])
        return

    every_question = find_questions()
    questions, before, after = every_question, [], []
    if position:
        if position > len(every_question):
            raise SystemExit(f"--q {position} is too high, there are only {len(every_question)} questions")
        questions = [every_question[position - 1]]
        before = every_question[:position - 1][-1:]  # Empty for the first question
        after = every_question[position:position + 1]  # Empty for the last one
    everything = set(languages) == set(LANGUAGES) and len(questions) == len(every_question)
    if flags.reset:
        reset_solutions(questions, languages, everything)
        return
    if flags.slow:
        time_scale = SLOW_TIMES
    run_tests(questions, languages, 1 if flags.slow else min(4, os.cpu_count() or 1))
    if position:
        show_question(questions[0], before, after)
    show_problems(questions)

    time = datetime.now()
    results = {"time": time.isoformat(timespec="seconds"), "questions": questions}
    (SRC / "results.json").write_text(json.dumps(results, indent=2), encoding="utf-8")
    page = SRC / "index.html"
    page.write_text(build_page(questions, time, before, after), encoding="utf-8")

    print(f"\nSaved to {page}")
    # Otherwise the languages and questions that didn't run would disappear from it
    if everything:
        PROGRESS.write_text(build_progress(questions, time), encoding="utf-8")
        print(f"Saved to {PROGRESS}")
    if not flags.no_open:
        webbrowser.open(page.as_uri())


if __name__ == "__main__":
    main()
