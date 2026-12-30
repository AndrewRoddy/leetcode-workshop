import assert from "node:assert/strict";
import { test } from "node:test";
import { removeLeafNodes } from "./main.ts";
import { makeTree, treeValues } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([1, 2, 3, 2, null, 2, 4]), 2)), [1, null, 3, null, 4]);
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([1, 3, 3, 3, 2]), 3)), [1, 3, null, null, 2]);
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([1, 2, null, 2, null, 2]), 2)), [1]);
});

test("edges", () => {
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([1, 1, 1]), 1)), []); // Everything is deleted
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([1, 2, 3]), 1)), [1, 2, 3]); // The 1 isn't a leaf
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([5]), 4)), [5]);
});
