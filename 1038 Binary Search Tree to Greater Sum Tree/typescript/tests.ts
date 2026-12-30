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
