import assert from "node:assert/strict";
import { test } from "node:test";
import { intersect } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(intersect([1, 2, 2, 1], [2, 2])), sorted([2, 2]));
    assert.deepEqual(sorted(intersect([4, 9, 5], [9, 4, 9, 8, 4])), sorted([4, 9]));
});

test("edges", () => {
    assert.deepEqual(sorted(intersect([1], [2])), sorted([]));
    assert.deepEqual(sorted(intersect([3], [3])), sorted([3]));
    assert.deepEqual(sorted(intersect([1, 1, 1], [1, 1])), sorted([1, 1]));
    assert.deepEqual(sorted(intersect([10, 2, 10], [10, 10, 2])), sorted([2, 10, 10]));
});
