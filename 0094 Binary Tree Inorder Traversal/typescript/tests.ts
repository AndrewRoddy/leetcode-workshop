import assert from "node:assert/strict";
import { test } from "node:test";
import { inorderTraversal } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(inorderTraversal(makeTree([1, null, 2, 3])), [1, 3, 2]);
    assert.deepEqual(inorderTraversal(makeTree([])), []);
    assert.deepEqual(inorderTraversal(makeTree([1])), [1]);
});

test("edges", () => {
    assert.deepEqual(inorderTraversal(makeTree([4, 2, 6, 1, 3, 5, 7])), [1, 2, 3, 4, 5, 6, 7]); // A search tree comes out sorted
    assert.deepEqual(inorderTraversal(makeTree([3, 2, null, 1])), [1, 2, 3]);
    assert.deepEqual(inorderTraversal(makeTree([1, 1, 1])), [1, 1, 1]);
});
