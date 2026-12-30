import assert from "node:assert/strict";
import { test } from "node:test";
import { kClosest } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(kClosest([[1, 3], [-2, 2]], 1)), sorted([[-2, 2]]));
    assert.deepEqual(sorted(kClosest([[3, 3], [5, -1], [-2, 4]], 2)), sorted([[3, 3], [-2, 4]]));
});

test("edges", () => {
    assert.deepEqual(sorted(kClosest([[0, 0]], 1)), sorted([[0, 0]]));
    assert.deepEqual(sorted(kClosest([[1, 1], [2, 2]], 2)), sorted([[1, 1], [2, 2]])); // All of them
    assert.deepEqual(sorted(kClosest([[-10, 0], [0, 1], [5, 5]], 1)), sorted([[0, 1]]));
});
