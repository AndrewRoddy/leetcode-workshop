import assert from "node:assert/strict";
import { test } from "node:test";
import { diameterOfBinaryTree } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(diameterOfBinaryTree(makeTree([1, 2, 3, 4, 5])), 3);
    assert.equal(diameterOfBinaryTree(makeTree([1, 2])), 1);
});

test("edges", () => {
    assert.equal(diameterOfBinaryTree(makeTree([1])), 0);
    assert.equal(diameterOfBinaryTree(makeTree([1, null, 2, null, 3])), 2);
    assert.equal(diameterOfBinaryTree(makeTree([1, 2, null, 3, 4, 5, null, null, 6, 7, null, null, 8])), 6); // The longest path misses the root
});
