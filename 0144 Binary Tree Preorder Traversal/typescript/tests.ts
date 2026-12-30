import assert from "node:assert/strict";
import { test } from "node:test";
import { preorderTraversal } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(preorderTraversal(makeTree([1, null, 2, 3])), [1, 2, 3]);
    assert.deepEqual(preorderTraversal(makeTree([])), []);
    assert.deepEqual(preorderTraversal(makeTree([1])), [1]);
});

test("edges", () => {
    assert.deepEqual(preorderTraversal(makeTree([4, 2, 6, 1, 3, 5, 7])), [4, 2, 1, 3, 6, 5, 7]);
    assert.deepEqual(preorderTraversal(makeTree([3, 2, null, 1])), [3, 2, 1]);
    assert.deepEqual(preorderTraversal(makeTree([-1, null, -2])), [-1, -2]);
});
