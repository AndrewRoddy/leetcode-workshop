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

test("big", () => {
    // 31 ones in a row is the biggest number that fits in 32 bits
    const ones: (number | null)[] = [1];
    for (let i = 0; i < 30; i++) ones.push(null, 1);
    assert.equal(sumRootToLeaf(makeTree(ones)), 2147483647);

    // A full tree of 511 nodes, with 0 on the left and 1 on the right. The leaves are 256 to 511 in binary
    const full = Array.from({ length: 511 }, (_, i) => (i + 1) % 2);
    assert.equal(sumRootToLeaf(makeTree(full)), 98176);
});
