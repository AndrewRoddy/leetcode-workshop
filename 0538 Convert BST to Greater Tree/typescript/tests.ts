import assert from "node:assert/strict";
import { test } from "node:test";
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
