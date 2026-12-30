import assert from "node:assert/strict";
import { test } from "node:test";
import { pruneTree } from "./main.ts";
import { makeTree, treeValues } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(treeValues(pruneTree(makeTree([1, null, 0, 0, 1]))), [1, null, 0, null, 1]);
    assert.deepEqual(treeValues(pruneTree(makeTree([1, 0, 1, 0, 0, 0, 1]))), [1, null, 1, null, 1]);
    assert.deepEqual(treeValues(pruneTree(makeTree([1, 1, 0, 1, 1, 0, 1, 0]))), [1, 1, 0, 1, 1, null, 1]);
});

test("edges", () => {
    assert.deepEqual(treeValues(pruneTree(makeTree([0]))), []); // Nothing is left
    assert.deepEqual(treeValues(pruneTree(makeTree([0, 0, 0]))), []);
    assert.deepEqual(treeValues(pruneTree(makeTree([1]))), [1]);
    assert.deepEqual(treeValues(pruneTree(makeTree([0, null, 1]))), [0, null, 1]);
});
