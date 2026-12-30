import assert from "node:assert/strict";
import { test } from "node:test";
import { combinationSum } from "./main.ts";

// The answer can be in any order, inside and out, so sort before comparing
function sorted<T>(groups: T[][]): T[][] {
    return groups.map((group) => [...group].sort()).sort();
}

test("examples", () => {
    assert.deepEqual(sorted(combinationSum([2, 3, 6, 7], 7)), sorted([[2, 2, 3], [7]]));
    assert.deepEqual(sorted(combinationSum([2, 3, 5], 8)), sorted([[2, 2, 2, 2], [2, 3, 3], [3, 5]]));
    assert.deepEqual(sorted(combinationSum([2], 1)), sorted([]));
});

test("edges", () => {
    assert.deepEqual(sorted(combinationSum([5], 5)), sorted([[5]]));
    assert.deepEqual(sorted(combinationSum([7, 3, 2], 7)), sorted([[2, 2, 3], [7]])); // The candidates aren't always sorted
    assert.deepEqual(sorted(combinationSum([4, 6], 9)), sorted([]));
});
