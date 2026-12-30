"""Runs the tests for every question, then shows the results in the browser.

    uv run main.py             run everything and open the page
    uv run main.py --no-open   run everything without opening the page
"""

import json
import os
import re
import signal
import subprocess
import sys
import tempfile
import webbrowser
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime
from html import escape
from pathlib import Path
from string import Template

ROOT = Path(__file__).resolve().parent
SRC = ROOT / "src"
LABELS = ["Easy", "Medium", "Hard"]

COMPILE_SECONDS = 60
CPP_SECONDS = 10
PYTHON_SECONDS = 60  # Longer because uv may need to set up the environment


def run(command, folder, seconds):
    """Runs a command and returns (exit code, output). The code is None if it never finished."""
    env = {k: v for k, v in os.environ.items() if k != "VIRTUAL_ENV"}
    try:
        process = subprocess.Popen(
            command, cwd=folder, env=env, stdin=subprocess.DEVNULL,
            stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
            text=True, encoding="utf-8", errors="replace",
            start_new_session=os.name != "nt",
        )
    except FileNotFoundError:
        return None, f"{command[0]} isn't installed or isn't on your PATH"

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
        return None, f"Took longer than {seconds} seconds"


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


# To add a language: folder name -> (name on the page, solution file, test file, how to test it)
LANGUAGES = {
    "cpp": ("C++", "main.cpp", "tests.cpp", test_cpp),
    "python": ("Python", "main.py", "tests.py", test_python),
}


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


def run_tests(questions):
    def run_one(job):
        question, language = job
        name, _, tests, test = LANGUAGES[language]
        folder = ROOT / question["folder"] / language
        if (folder / tests).exists():
            passed, output = test(folder)
            status = "pass" if passed else "fail"
        else:
            status, output = "untested", ""
        question["results"][language] = {"status": status, "output": output}
        return question, name, status, output

    jobs = [
        (question, language)
        for question in questions
        for language, (_, solution, tests, _) in LANGUAGES.items()
        if any((ROOT / question["folder"] / language / file).exists() for file in (solution, tests))
    ]
    with ThreadPoolExecutor(max_workers=min(4, os.cpu_count() or 1)) as pool:
        for question, name, status, output in pool.map(run_one, jobs):
            print(f"{status.upper():<9} {question['number']} {question['title']} ({name})")
            if status == "fail":
                print("\n".join("          " + line for line in output.splitlines()[-15:]))


def language_scores(questions):
    """Lines like 'C++: 8 of 9 passing', counting only questions that have that language"""
    scores = []
    for language, (name, *_) in LANGUAGES.items():
        statuses = [q["results"][language]["status"] for q in questions if language in q["results"]]
        if statuses:
            scores.append(f"{name}: {statuses.count('pass')} of {len(statuses)} passing")
    return scores


def build_page(questions, time):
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

    template = Template((SRC / "template.html").read_text(encoding="utf-8"))
    return template.substitute(
        scores="".join(f"<li>{score}</li>" for score in language_scores(questions)),
        time=f"{time:%B} {time.day}, {time.year} at {time:%H:%M}",
        columns="".join(f'<th class="result">{LANGUAGES[language][0]}</th>' for language in used),
        rows="\n".join(rows),
    )


def main():
    questions = find_questions()
    run_tests(questions)

    time = datetime.now()
    results = {"time": time.isoformat(timespec="seconds"), "questions": questions}
    (SRC / "results.json").write_text(json.dumps(results, indent=2), encoding="utf-8")
    page = SRC / "index.html"
    page.write_text(build_page(questions, time), encoding="utf-8")

    print("\n" + "\n".join(language_scores(questions)))
    print(f"Saved to {page}")
    if "--no-open" not in sys.argv:
        webbrowser.open(page.as_uri())


if __name__ == "__main__":
    main()
