import assert from "node:assert/strict";
import { test } from "node:test";
import { findLeaves } from "./main.ts";
import { makeTree } from "./tree.ts";

// Each group can be in any order, so sort before comparing
function sorted<T>(groups: T[][]): T[][] {
    return groups.map((group) => [...group].sort());
}

test("examples", () => {
    assert.deepEqual(sorted(findLeaves(makeTree([1, 2, 3, 4, 5]))), sorted([[4, 5, 3], [2], [1]]));
    assert.deepEqual(sorted(findLeaves(makeTree([1]))), sorted([[1]]));
});

test("edges", () => {
    assert.deepEqual(sorted(findLeaves(makeTree([1, 2, null, 3]))), sorted([[3], [2], [1]]));
    assert.deepEqual(sorted(findLeaves(makeTree([1, 2, 3]))), sorted([[2, 3], [1]]));
    assert.deepEqual(sorted(findLeaves(makeTree([1, 2, 3, null, 4, null, null, 5]))), sorted([[5, 3], [4], [2], [1]]));
});

test("more edges", () => {
    assert.deepEqual(sorted(findLeaves(makeTree([1, 2, 3, 4, 5, null, null, 6]))), sorted([[6, 5, 3], [4], [2], [1]])); // 5 and 3 are leaves, even though 6 is further down
});

test("biggest", () => {
    // 100 nodes in one long chain, the most LeetCode allows
    const values: (number | null)[] = [0];
    for (let i = 1; i < 100; i++) values.push(null, i);
    const expected = Array.from({ length: 100 }, (_, i) => [99 - i]);
    assert.deepEqual(sorted(findLeaves(makeTree(values))), sorted(expected));
});
