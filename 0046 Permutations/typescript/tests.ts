import assert from "node:assert/strict";
import { test } from "node:test";
import { permute } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(permute([1, 2, 3])), sorted([[1, 2, 3], [1, 3, 2], [2, 1, 3], [2, 3, 1], [3, 1, 2], [3, 2, 1]]));
    assert.deepEqual(sorted(permute([0, 1])), sorted([[0, 1], [1, 0]]));
    assert.deepEqual(sorted(permute([1])), sorted([[1]]));
});

test("negatives", () => {
    assert.deepEqual(sorted(permute([-1, 5])), sorted([[-1, 5], [5, -1]]));
    assert.deepEqual(sorted(permute([0, -1, 1])), sorted([[0, -1, 1], [0, 1, -1], [-1, 0, 1], [-1, 1, 0], [1, 0, -1], [1, -1, 0]]));
});

test("more edges", () => {
    assert.deepEqual(sorted(permute([1, 2, 3, 4])), sorted([[1, 2, 3, 4], [1, 2, 4, 3], [1, 3, 2, 4], [1, 3, 4, 2], [1, 4, 2, 3], [1, 4, 3, 2], [2, 1, 3, 4], [2, 1, 4, 3], [2, 3, 1, 4], [2, 3, 4, 1], [2, 4, 1, 3], [2, 4, 3, 1], [3, 1, 2, 4], [3, 1, 4, 2], [3, 2, 1, 4], [3, 2, 4, 1], [3, 4, 1, 2], [3, 4, 2, 1], [4, 1, 2, 3], [4, 1, 3, 2], [4, 2, 1, 3], [4, 2, 3, 1], [4, 3, 1, 2], [4, 3, 2, 1]]));
});
