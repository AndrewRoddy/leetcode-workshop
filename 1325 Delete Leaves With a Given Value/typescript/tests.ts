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

test("more edges", () => {
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([1, 2, 2, 2, 2, 2, 2]), 2)), [1]); // Both sides disappear
    assert.deepEqual(treeValues(removeLeafNodes(makeTree([2, 2, 2, 2, 3]), 2)), [2, 2, null, null, 3]); // The 3 keeps its parents
});

test("long chain", () => {
    // Every 2 becomes a leaf once the one below it is gone
    const values: (number | null)[] = [1];
    for (let i = 1; i < 1000; i++) values.push(null, i === 0 ? 1 : 2);
    assert.deepEqual(treeValues(removeLeafNodes(makeTree(values), 2)), [1]);
});

test("full tree", () => {
    const values = Array.from({ length: 1023 }, (_, i) => 7);
    assert.deepEqual(treeValues(removeLeafNodes(makeTree(values), 7)), []);
});
