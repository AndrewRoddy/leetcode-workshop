import assert from "node:assert/strict";
import { test } from "node:test";
import { levelOrder } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(levelOrder(makeTree([3, 9, 20, null, null, 15, 7])), [[3], [9, 20], [15, 7]]);
    assert.deepEqual(levelOrder(makeTree([1])), [[1]]);
    assert.deepEqual(levelOrder(makeTree([])), []);
});

test("edges", () => {
    assert.deepEqual(levelOrder(makeTree([1, 2, 3, 4, null, null, 5])), [[1], [2, 3], [4, 5]]); // 4 and 5 have different parents
    assert.deepEqual(levelOrder(makeTree([1, null, 2, null, 3])), [[1], [2], [3]]);
});
