import assert from "node:assert/strict";
import { test } from "node:test";
import { findBottomLeftValue } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(findBottomLeftValue(makeTree([2, 1, 3])), 1);
    assert.equal(findBottomLeftValue(makeTree([1, 2, 3, 4, null, 5, 6, null, null, 7])), 7);
});

test("edges", () => {
    assert.equal(findBottomLeftValue(makeTree([-1])), -1);
    assert.equal(findBottomLeftValue(makeTree([1, null, 2])), 2); // Only a right side
    assert.equal(findBottomLeftValue(makeTree([1, 2, 3, null, 4, 5])), 4);
});
