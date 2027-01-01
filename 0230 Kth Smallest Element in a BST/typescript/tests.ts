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

test("more edges", () => {
    assert.equal(kthSmallest(makeTree([5, 3, 6, 2, 4, null, null, 1]), 4), 4);
    assert.equal(kthSmallest(makeTree([2, 1, 3]), 1), 1);
    assert.equal(kthSmallest(makeTree([2, 1, 3]), 3), 3);
});

test("long chain", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, i);
    assert.equal(kthSmallest(makeTree(values), 1000), 999);
});

test("long chain left", () => {
    const values: (number | null)[] = [999];
    for (let i = 1; i < 1000; i++) values.push(999 - i, null);
    assert.equal(kthSmallest(makeTree(values), 1), 0);
});
