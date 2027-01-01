import assert from "node:assert/strict";
import { test } from "node:test";
import { combinationSum3 } from "./main.ts";

// The answer can be in any order, inside and out, so sort before comparing
function sorted<T>(groups: T[][]): T[][] {
    return groups.map((group) => [...group].sort()).sort();
}

test("examples", () => {
    assert.deepEqual(sorted(combinationSum3(3, 7)), sorted([[1, 2, 4]]));
    assert.deepEqual(sorted(combinationSum3(3, 9)), sorted([[1, 2, 6], [1, 3, 5], [2, 3, 4]]));
    assert.deepEqual(sorted(combinationSum3(4, 1)), sorted([]));
});

test("edges", () => {
    assert.deepEqual(sorted(combinationSum3(9, 45)), sorted([[1, 2, 3, 4, 5, 6, 7, 8, 9]])); // Uses every number
    assert.deepEqual(sorted(combinationSum3(2, 18)), sorted([])); // Can't use 9 twice
    assert.deepEqual(sorted(combinationSum3(2, 17)), sorted([[8, 9]]));
});

test("more edges", () => {
    assert.deepEqual(sorted(combinationSum3(4, 10)), sorted([[1, 2, 3, 4]])); // The smallest four
    assert.deepEqual(sorted(combinationSum3(3, 15)), sorted([[1, 5, 9], [1, 6, 8], [2, 4, 9], [2, 5, 8], [2, 6, 7], [3, 4, 8], [3, 5, 7], [4, 5, 6]]));
    assert.deepEqual(sorted(combinationSum3(8, 36)), sorted([[1, 2, 3, 4, 5, 6, 7, 8]]));
    assert.deepEqual(sorted(combinationSum3(2, 3)), sorted([[1, 2]]));
    assert.deepEqual(sorted(combinationSum3(9, 44)), sorted([]));
});
