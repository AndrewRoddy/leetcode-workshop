import assert from "node:assert/strict";
import { test } from "node:test";
import { kthSmallest } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(kthSmallest(makeTree([3, 1, 4, null, 2]), 1), 1);
    assert.equal(kthSmallest(makeTree([5, 3, 6, 2, 4, null, null, 1]), 3), 3);
});

test("edges", () => {
    assert.equal(kthSmallest(makeTree([7]), 1), 7);
    assert.equal(kthSmallest(makeTree([5, 3, 6, 2, 4, null, null, 1]), 6), 6); // The largest
    assert.equal(kthSmallest(makeTree([1, null, 2, null, 3]), 2), 2);
});
