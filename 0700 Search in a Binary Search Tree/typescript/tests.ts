import assert from "node:assert/strict";
import { test } from "node:test";
import { searchBST } from "./main.ts";
import { makeTree, treeValues } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(treeValues(searchBST(makeTree([4, 2, 7, 1, 3]), 2)), [2, 1, 3]);
    assert.deepEqual(treeValues(searchBST(makeTree([4, 2, 7, 1, 3]), 5)), []);
});

test("edges", () => {
    assert.deepEqual(treeValues(searchBST(makeTree([1]), 1)), [1]);
    assert.deepEqual(treeValues(searchBST(makeTree([1]), 2)), []);
    assert.deepEqual(treeValues(searchBST(makeTree([4, 2, 7, 1, 3]), 4)), [4, 2, 7, 1, 3]); // The root itself
    assert.deepEqual(treeValues(searchBST(makeTree([10, 5, 15, null, 8, 12]), 12)), [12]);
});
