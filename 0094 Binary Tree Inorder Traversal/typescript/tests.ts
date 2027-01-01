import assert from "node:assert/strict";
import { test } from "node:test";
import { inorderTraversal } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(inorderTraversal(makeTree([1, null, 2, 3])), [1, 3, 2]);
    assert.deepEqual(inorderTraversal(makeTree([1, 2, 3, 4, 5, null, 8, null, null, 6, 7, 9])), [4, 2, 6, 5, 7, 1, 3, 9, 8]);
    assert.deepEqual(inorderTraversal(makeTree([])), []);
    assert.deepEqual(inorderTraversal(makeTree([1])), [1]);
});

test("edges", () => {
    assert.deepEqual(inorderTraversal(makeTree([4, 2, 6, 1, 3, 5, 7])), [1, 2, 3, 4, 5, 6, 7]); // A search tree comes out sorted
    assert.deepEqual(inorderTraversal(makeTree([3, 2, null, 1])), [1, 2, 3]);
    assert.deepEqual(inorderTraversal(makeTree([1, 1, 1])), [1, 1, 1]);
});

test("biggest", () => {
    // 100 nodes in one long chain, the most LeetCode allows
    const left: (number | null)[] = [100];
    const right: (number | null)[] = [1];
    for (let i = 1; i < 100; i++) {
        left.push(100 - i, null);
        right.push(null, i + 1);
    }
    const up = Array.from({ length: 100 }, (_, i) => i + 1);
    assert.deepEqual(inorderTraversal(makeTree(left)), up);
    assert.deepEqual(inorderTraversal(makeTree(right)), up);
});
