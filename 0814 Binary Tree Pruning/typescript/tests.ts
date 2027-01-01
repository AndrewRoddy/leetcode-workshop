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

test("more edges", () => {
    assert.deepEqual(treeValues(pruneTree(makeTree([1, 0, 0, 0, 0, 0, 0]))), [1]);
    assert.deepEqual(treeValues(pruneTree(makeTree([0, 0, 0, 0, 1]))), [0, 0, null, null, 1]); // The 1 keeps its parents
});

test("biggest", () => {
    // 200 nodes in one long chain, the most LeetCode allows
    const values: (number | null)[] = [1];
    for (let i = 1; i < 200; i++) values.push(null, i === 0 ? 1 : 0);
    assert.deepEqual(treeValues(pruneTree(makeTree(values))), [1]);
});

test("biggest kept", () => {
    // The 1 at the end keeps everything
    const values: (number | null)[] = [0];
    for (let i = 1; i < 200; i++) values.push(null, i === 199 ? 1 : 0);
    const expected: (number | null)[] = [0];
    for (let i = 1; i < 200; i++) expected.push(null, i === 199 ? 1 : 0);
    assert.deepEqual(treeValues(pruneTree(makeTree(values))), expected);
});
