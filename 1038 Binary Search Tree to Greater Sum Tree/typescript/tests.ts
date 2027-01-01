import assert from "node:assert/strict";
import { test } from "node:test";
import { bstToGst } from "./main.ts";
import { makeTree, treeValues } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(treeValues(bstToGst(makeTree([4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8]))), [30, 36, 21, 36, 35, 26, 15, null, null, null, 33, null, null, null, 8]);
    assert.deepEqual(treeValues(bstToGst(makeTree([0, null, 1]))), [1, null, 1]);
});

test("edges", () => {
    assert.deepEqual(treeValues(bstToGst(makeTree([5]))), [5]);
    assert.deepEqual(treeValues(bstToGst(makeTree([2, 1, 3]))), [5, 6, 3]);
    assert.deepEqual(treeValues(bstToGst(makeTree([3, 2, null, 1]))), [3, 5, null, 6]);
});

test("more edges", () => {
    assert.deepEqual(treeValues(bstToGst(makeTree([3, 2, null, 1]))), [3, 5, null, 6]); // Only left sides
    assert.deepEqual(treeValues(bstToGst(makeTree([2, 0, 3, null, 1]))), [5, 6, 3, null, 6]);
});

test("biggest", () => {
    // 100 nodes in one long chain, the most LeetCode allows
    const values: (number | null)[] = [1];
    for (let i = 1; i < 100; i++) values.push(null, i + 1);
    const expected: (number | null)[] = [5050];
    for (let i = 1; i < 100; i++) expected.push(null, Math.floor((10100 - i * (i + 1)) / 2));
    assert.deepEqual(treeValues(bstToGst(makeTree(values))), expected);
});
