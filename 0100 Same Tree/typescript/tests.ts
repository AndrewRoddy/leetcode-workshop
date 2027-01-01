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

test("more edges", () => {
    assert.equal(isSameTree(makeTree([1, 2, null, 3]), makeTree([1, 2, null, null, 3])), false); // Same values, but the 3 is on the other side
});

test("biggest", () => {
    // 100 nodes in one long chain, the most LeetCode allows
    const values1: (number | null)[] = [0];
    for (let i = 1; i < 100; i++) values1.push(null, i);
    const values2: (number | null)[] = [0];
    for (let i = 1; i < 100; i++) values2.push(null, i);
    assert.equal(isSameTree(makeTree(values1), makeTree(values2)), true);
});

test("mirrored", () => {
    // The same values, but on opposite sides
    const values1: (number | null)[] = [0];
    for (let i = 1; i < 100; i++) values1.push(i, null);
    const values2: (number | null)[] = [0];
    for (let i = 1; i < 100; i++) values2.push(null, i);
    assert.equal(isSameTree(makeTree(values1), makeTree(values2)), false);
});
