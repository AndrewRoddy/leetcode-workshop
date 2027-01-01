import assert from "node:assert/strict";
import { test } from "node:test";
import { allPathsSourceTarget } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(allPathsSourceTarget([[1, 2], [3], [3], []])), sorted([[0, 1, 3], [0, 2, 3]]));
    assert.deepEqual(sorted(allPathsSourceTarget([[4, 3, 1], [3, 2, 4], [3], [4], []])), sorted([[0, 4], [0, 3, 4], [0, 1, 3, 4], [0, 1, 2, 3, 4], [0, 1, 4]]));
});

test("edges", () => {
    assert.deepEqual(sorted(allPathsSourceTarget([[1], []])), sorted([[0, 1]]));
    assert.deepEqual(sorted(allPathsSourceTarget([[1], [], []])), sorted([])); // Can't reach the end
    assert.deepEqual(sorted(allPathsSourceTarget([[1, 2, 3], [2], [3], []])), sorted([[0, 1, 2, 3], [0, 2, 3], [0, 3]]));
});

test("more edges", () => {
    assert.deepEqual(sorted(allPathsSourceTarget([[2], [], [1]])), sorted([[0, 2]])); // The path ends at 2, even though 2 leads to 1
    assert.deepEqual(sorted(allPathsSourceTarget([[2], [2], []])), sorted([[0, 2]]));
    assert.deepEqual(sorted(allPathsSourceTarget([[1, 2], [3], [3], [4], []])), sorted([[0, 1, 3, 4], [0, 2, 3, 4]]));
});
