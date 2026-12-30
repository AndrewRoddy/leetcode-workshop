import assert from "node:assert/strict";
import { test } from "node:test";
import { isSameTree } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(isSameTree(makeTree([1, 2, 3]), makeTree([1, 2, 3])), true);
    assert.equal(isSameTree(makeTree([1, 2]), makeTree([1, null, 2])), false);
    assert.equal(isSameTree(makeTree([1, 2, 1]), makeTree([1, 1, 2])), false);
});

test("edges", () => {
    assert.equal(isSameTree(makeTree([]), makeTree([])), true);
    assert.equal(isSameTree(makeTree([]), makeTree([0])), false);
    assert.equal(isSameTree(makeTree([1]), makeTree([1, 2])), false);
    assert.equal(isSameTree(makeTree([1, 2, 3, null, 4]), makeTree([1, 2, 3, null, 5])), false); // Only the last node differs
});
