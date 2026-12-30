import assert from "node:assert/strict";
import { test } from "node:test";
import { rightSideView } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(rightSideView(makeTree([1, 2, 3, null, 5, null, 4])), [1, 3, 4]);
    assert.deepEqual(rightSideView(makeTree([1, 2, 3, 4, null, null, null, 5])), [1, 3, 4, 5]);
    assert.deepEqual(rightSideView(makeTree([1, null, 3])), [1, 3]);
    assert.deepEqual(rightSideView(makeTree([])), []);
});

test("edges", () => {
    assert.deepEqual(rightSideView(makeTree([1, 2])), [1, 2]);
    assert.deepEqual(rightSideView(makeTree([1, 2, 3, 4, 5])), [1, 3, 5]);
});
