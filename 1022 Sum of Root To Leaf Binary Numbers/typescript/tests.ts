import assert from "node:assert/strict";
import { test } from "node:test";
import { sumRootToLeaf } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(sumRootToLeaf(makeTree([1, 0, 1, 0, 1, 0, 1])), 22);
    assert.equal(sumRootToLeaf(makeTree([0])), 0);
});

test("edges", () => {
    assert.equal(sumRootToLeaf(makeTree([1])), 1);
    assert.equal(sumRootToLeaf(makeTree([1, 1])), 3); // Only one leaf
    assert.equal(sumRootToLeaf(makeTree([1, null, 0])), 2);
    assert.equal(sumRootToLeaf(makeTree([0, 1, 0, null, 1])), 3); // Starts with a 0
});
