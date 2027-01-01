import assert from "node:assert/strict";
import { test } from "node:test";
import { distanceK } from "./main.ts";
import { TreeNode, makeTree } from "./tree.ts";

function findNode(root: TreeNode | null, value: number): TreeNode | null {
    if (root === null || root.val === value) return root;
    return findNode(root.left, value) ?? findNode(root.right, value);
}

// target has to be a node from the tree, so this finds it by value
// The answer can be in any order, so it is sorted too
function run(values: (number | null)[], target: number, k: number): number[] {
    const root = makeTree(values);
    return distanceK(root, findNode(root, target), k).sort((a, b) => a - b);
}

test("examples", () => {
    assert.deepEqual(run([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4], 5, 2), [1, 4, 7]);
    assert.deepEqual(run([1], 1, 3), []);
});

test("edges", () => {
    assert.deepEqual(run([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4], 5, 0), [5]); // Zero steps away is the node itself
    assert.deepEqual(run([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4], 7, 3), [3, 6]);
    assert.deepEqual(run([0, 1, null, 3, 2], 2, 1), [1]);
    assert.deepEqual(run([1, 2, null, 3], 1, 2), [3]);
});

test("more edges", () => {
    assert.deepEqual(run([1, 2, 3, 4, 5, 6, 7], 2, 3), [6, 7]); // Up through the root and back down
    assert.deepEqual(run([1, 2, 3, 4, 5, 6, 7], 1, 2), [4, 5, 6, 7]);
    assert.deepEqual(run([1, 2, 3], 2, 5), []);
});

test("biggest", () => {
    // 500 nodes in one long chain, the most LeetCode allows
    const values: (number | null)[] = [0];
    for (let i = 1; i < 500; i++) values.push(null, i);
    assert.deepEqual(run(values, 250, 100), [150, 350]);
});

test("biggest end to end", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 500; i++) values.push(null, i);
    assert.deepEqual(run(values, 499, 499), [0]);
});
