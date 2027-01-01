import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { convertBST } from "./main.ts";
import { makeTree, treeValues } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(treeValues(convertBST(makeTree([4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8]))), [30, 36, 21, 36, 35, 26, 15, null, null, null, 33, null, null, null, 8]);
    assert.deepEqual(treeValues(convertBST(makeTree([0, null, 1]))), [1, null, 1]);
});

test("edges", () => {
    assert.deepEqual(treeValues(convertBST(makeTree([]))), []);
    assert.deepEqual(treeValues(convertBST(makeTree([3, 2, 4, 1]))), [7, 9, 4, 10]);
    assert.deepEqual(treeValues(convertBST(makeTree([-1, -3, 2]))), [1, -2, 2]); // Negative numbers
});

test("more edges", () => {
    assert.deepEqual(treeValues(convertBST(makeTree([2, 0, 3, null, 1]))), [5, 6, 3, null, 6]);
});

test("long chain", () => {
    const values: (number | null)[] = [1];
    for (let i = 1; i < 1000; i++) values.push(null, i + 1);
    const expected: (number | null)[] = [500500];
    for (let i = 1; i < 1000; i++) expected.push(null, Math.floor((1001000 - i * (i + 1)) / 2));
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(treeValues(convertBST(makeTree(values))), expected));
});
