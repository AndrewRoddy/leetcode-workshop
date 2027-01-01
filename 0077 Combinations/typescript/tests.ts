import assert from "node:assert/strict";
import { test } from "node:test";
import { combine } from "./main.ts";

// The answer can be in any order, inside and out, so sort before comparing
function sorted<T>(groups: T[][]): T[][] {
    return groups.map((group) => [...group].sort()).sort();
}

test("examples", () => {
    assert.deepEqual(sorted(combine(4, 2)), sorted([[1, 2], [1, 3], [1, 4], [2, 3], [2, 4], [3, 4]]));
    assert.deepEqual(sorted(combine(1, 1)), sorted([[1]]));
});

test("edges", () => {
    assert.deepEqual(sorted(combine(3, 3)), sorted([[1, 2, 3]]));
    assert.deepEqual(sorted(combine(3, 1)), sorted([[1], [2], [3]]));
    assert.deepEqual(sorted(combine(5, 4)), sorted([[1, 2, 3, 4], [1, 2, 3, 5], [1, 2, 4, 5], [1, 3, 4, 5], [2, 3, 4, 5]]));
});

test("more edges", () => {
    assert.deepEqual(sorted(combine(2, 1)), sorted([[1], [2]]));
    assert.deepEqual(sorted(combine(6, 5)), sorted([[1, 2, 3, 4, 5], [1, 2, 3, 4, 6], [1, 2, 3, 5, 6], [1, 2, 4, 5, 6], [1, 3, 4, 5, 6], [2, 3, 4, 5, 6]]));
    assert.deepEqual(sorted(combine(20, 20)), sorted([[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20]])); // All of them
    assert.deepEqual(sorted(combine(20, 1)), sorted([[1], [2], [3], [4], [5], [6], [7], [8], [9], [10], [11], [12], [13], [14], [15], [16], [17], [18], [19], [20]]));
});
