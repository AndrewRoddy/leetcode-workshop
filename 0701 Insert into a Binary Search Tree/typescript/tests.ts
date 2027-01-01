import assert from "node:assert/strict";
import { test } from "node:test";
import { insertIntoBST } from "./main.ts";
import { TreeNode, makeTree } from "./tree.ts";

function inorder(root: TreeNode | null): number[] {
    return root ? [...inorder(root.left), root.val, ...inorder(root.right)] : [];
}

// Any tree works, as long as it has the right values in order
function isValid(root: TreeNode | null, expected: number[]): boolean {
    return inorder(root).join() === expected.join();
}

test("examples", () => {
    assert.ok(isValid(insertIntoBST(makeTree([4, 2, 7, 1, 3]), 5), [1, 2, 3, 4, 5, 7]));
    assert.ok(isValid(insertIntoBST(makeTree([40, 20, 60, 10, 30, 50, 70]), 25), [10, 20, 25, 30, 40, 50, 60, 70]));
    assert.ok(isValid(insertIntoBST(makeTree([]), 5), [5]));
});

test("edges", () => {
    assert.ok(isValid(insertIntoBST(makeTree([1]), 2), [1, 2]));
    assert.ok(isValid(insertIntoBST(makeTree([5, 3, 8]), -4), [-4, 3, 5, 8])); // New smallest
    assert.ok(isValid(insertIntoBST(makeTree([5, 3, 8]), 100), [3, 5, 8, 100])); // New largest
});

test("more edges", () => {
    assert.ok(isValid(insertIntoBST(makeTree([5, 3, 8, 2, 4, 7, 9]), 6), [2, 3, 4, 5, 6, 7, 8, 9]));
    assert.ok(isValid(insertIntoBST(makeTree([100, 50]), 75), [50, 75, 100]));
});

test("long chain", () => {
    // Every even number, so 999 goes in the middle
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, i * 2);
    const expected = Array.from({ length: 1001 }, (_, i) => i < 500 ? i * 2 : i === 500 ? 999 : i * 2 - 2);
    assert.ok(isValid(insertIntoBST(makeTree(values), 999), expected));
});
