import assert from "node:assert/strict";
import { test } from "node:test";
import { preorderTraversal } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(preorderTraversal(makeTree([1, null, 2, 3])), [1, 2, 3]);
    assert.deepEqual(preorderTraversal(makeTree([1, 2, 3, 4, 5, null, 8, null, null, 6, 7, 9])), [1, 2, 4, 5, 6, 7, 3, 8, 9]);
    assert.deepEqual(preorderTraversal(makeTree([])), []);
    assert.deepEqual(preorderTraversal(makeTree([1])), [1]);
});

test("edges", () => {
    assert.deepEqual(preorderTraversal(makeTree([4, 2, 6, 1, 3, 5, 7])), [4, 2, 1, 3, 6, 5, 7]);
    assert.deepEqual(preorderTraversal(makeTree([3, 2, null, 1])), [3, 2, 1]);
    assert.deepEqual(preorderTraversal(makeTree([-1, null, -2])), [-1, -2]);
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
    assert.deepEqual(preorderTraversal(makeTree(left)), up.toReversed());
    assert.deepEqual(preorderTraversal(makeTree(right)), up);
});
