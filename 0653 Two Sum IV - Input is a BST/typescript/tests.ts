import assert from "node:assert/strict";
import { test } from "node:test";
import { findTarget } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(findTarget(makeTree([5, 3, 6, 2, 4, null, 7]), 9), true);
    assert.equal(findTarget(makeTree([5, 3, 6, 2, 4, null, 7]), 28), false);
});

test("edges", () => {
    assert.equal(findTarget(makeTree([1]), 2), false); // Can't use the 1 twice
    assert.equal(findTarget(makeTree([2, 1, 3]), 4), true);
    assert.equal(findTarget(makeTree([2, 1, 3]), 6), false);
    assert.equal(findTarget(makeTree([0, -2, 3]), 1), true);
});
