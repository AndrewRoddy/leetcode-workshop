import assert from "node:assert/strict";
import { test } from "node:test";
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
