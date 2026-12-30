import assert from "node:assert/strict";
import { test } from "node:test";
import { getAllElements } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(getAllElements(makeTree([2, 1, 4]), makeTree([1, 0, 3])), [0, 1, 1, 2, 3, 4]);
    assert.deepEqual(getAllElements(makeTree([1, null, 8]), makeTree([8, 1])), [1, 1, 8, 8]);
});

test("edges", () => {
    assert.deepEqual(getAllElements(makeTree([]), makeTree([])), []);
    assert.deepEqual(getAllElements(makeTree([]), makeTree([5, 1, 7])), [1, 5, 7]);
    assert.deepEqual(getAllElements(makeTree([0, -10, 10]), makeTree([])), [-10, 0, 10]);
    assert.deepEqual(getAllElements(makeTree([2, 1, 3]), makeTree([5, 4, 6])), [1, 2, 3, 4, 5, 6]);
});
