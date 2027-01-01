import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { findDuplicate } from "./main.ts";

// The answer can be in any order, inside and out, so sort before comparing
function sorted<T>(groups: T[][]): T[][] {
    return groups.map((group) => [...group].sort()).sort();
}

test("examples", () => {
    assert.deepEqual(sorted(findDuplicate(["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)", "root 4.txt(efgh)"])), sorted([["root/a/2.txt", "root/c/d/4.txt", "root/4.txt"], ["root/a/1.txt", "root/c/3.txt"]]));
    assert.deepEqual(sorted(findDuplicate(["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)"])), sorted([["root/a/2.txt", "root/c/d/4.txt"], ["root/a/1.txt", "root/c/3.txt"]]));
});

test("edges", () => {
    assert.deepEqual(sorted(findDuplicate(["root 1.txt(a) 2.txt(b)"])), sorted([])); // No matches
    assert.deepEqual(sorted(findDuplicate(["root 1.txt(same) 2.txt(same)"])), sorted([["root/1.txt", "root/2.txt"]])); // Both in one folder
});

test("more edges", () => {
    assert.deepEqual(sorted(findDuplicate(["a x.txt(1)", "b x.txt(2)"])), sorted([])); // The same name, but different contents
    assert.deepEqual(sorted(findDuplicate(["a x.txt(1)", "b y.txt(1)", "c z.txt(1)"])), sorted([["a/x.txt", "b/y.txt", "c/z.txt"]])); // Three matches
    assert.deepEqual(sorted(findDuplicate(["a x.txt(1) y.txt(2)", "b z.txt(2) w.txt(3)"])), sorted([["a/y.txt", "b/z.txt"]])); // Only one of them has a match
});

test("biggest", () => {
    // 20,000 folders, the most LeetCode allows. Every file has one match
    const paths = Array.from({ length: 20000 }, (_, i) => `d${i} f.txt(c${i % 10000})`);
    const expected = Array.from({ length: 10000 }, (_, i) => [`d${i}/f.txt`, `d${i + 10000}/f.txt`]);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(sorted(findDuplicate(paths)), sorted(expected)));
});
