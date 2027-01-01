import assert from "node:assert/strict";
import { test } from "node:test";
import { leafSimilar } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(leafSimilar(makeTree([3, 5, 1, 6, 2, 9, 8, null, null, 7, 4]), makeTree([3, 5, 1, 6, 7, 4, 2, null, null, null, null, null, null, 9, 8])), true);
    assert.equal(leafSimilar(makeTree([1, 2, 3]), makeTree([1, 3, 2])), false);
});

test("edges", () => {
    assert.equal(leafSimilar(makeTree([1]), makeTree([1])), true);
    assert.equal(leafSimilar(makeTree([1]), makeTree([2])), false);
    assert.equal(leafSimilar(makeTree([1, 2]), makeTree([5, null, 2])), true); // Different shapes, same leaf
    assert.equal(leafSimilar(makeTree([1, 2, 3]), makeTree([1, 2])), false); // One has an extra leaf
});

test("more edges", () => {
    assert.equal(leafSimilar(makeTree([3, 1, 12]), makeTree([3, 11, 2])), false); // 1, 12 and 11, 2 look the same when joined together
    assert.equal(leafSimilar(makeTree([1, 2, 3, 4, 5]), makeTree([1, 4, 2, null, null, 5, 3])), true);
});

test("big", () => {
    // Full trees of 127 nodes, where only the last leaf is different
    const values1 = Array.from({ length: 127 }, (_, i) => i);
    const values2 = Array.from({ length: 127 }, (_, i) => i < 126 ? i : 0);
    assert.equal(leafSimilar(makeTree(values1), makeTree(values2)), false);
});
