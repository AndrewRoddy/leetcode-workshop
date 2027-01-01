import assert from "node:assert/strict";
import { test } from "node:test";
import { balanceBST } from "./main.ts";
import { TreeNode, makeTree } from "./tree.ts";

function inorder(root: TreeNode | null): number[] {
    return root ? [...inorder(root.left), root.val, ...inorder(root.right)] : [];
}

// Returns the height, or -1 if any node is unbalanced
function height(root: TreeNode | null): number {
    if (!root) return 0;
    const left = height(root.left), right = height(root.right);
    if (left < 0 || right < 0 || Math.abs(left - right) > 1) return -1;
    return 1 + Math.max(left, right);
}

// Any balanced tree works, as long as it has the right values in order
function isValid(root: TreeNode | null, expected: number[]): boolean {
    return inorder(root).join() === expected.join() && height(root) >= 0;
}

test("examples", () => {
    assert.ok(isValid(balanceBST(makeTree([1, null, 2, null, 3, null, 4])), [1, 2, 3, 4]));
    assert.ok(isValid(balanceBST(makeTree([2, 1, 3])), [1, 2, 3]));
});

test("edges", () => {
    assert.ok(isValid(balanceBST(makeTree([1])), [1]));
    assert.ok(isValid(balanceBST(makeTree([5, 4, null, 3, null, 2, null, 1])), [1, 2, 3, 4, 5]));
    assert.ok(isValid(balanceBST(makeTree([1, null, 7, 2, null, null, 6, 3, null, null, 5, 4])), [1, 2, 3, 4, 5, 6, 7])); // Zigzags down
});

test("more edges", () => {
    assert.ok(isValid(balanceBST(makeTree([4, 3, null, 2, null, 1])), [1, 2, 3, 4]));
});

test("long chain", () => {
    const values: (number | null)[] = [1];
    for (let i = 1; i < 1000; i++) values.push(null, i + 1);
    const expected = Array.from({ length: 1000 }, (_, i) => i + 1);
    assert.ok(isValid(balanceBST(makeTree(values)), expected));
});

test("long chain left", () => {
    const values: (number | null)[] = [1000];
    for (let i = 1; i < 1000; i++) values.push(1000 - i, null);
    const expected = Array.from({ length: 1000 }, (_, i) => i + 1);
    assert.ok(isValid(balanceBST(makeTree(values)), expected));
});
