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

test("more edges", () => {
    assert.equal(findBottomLeftValue(makeTree([1, 2, 3, 4, null, null, 5, null, null, 6])), 6); // The deepest is on the right side
    assert.equal(findBottomLeftValue(makeTree([5, 4, 6, 3, null, null, 7])), 3);
    assert.equal(findBottomLeftValue(makeTree([0, null, -1])), -1);
});

test("big", () => {
    // A full tree with 13 levels
    const values = Array.from({ length: 8191 }, (_, i) => i);
    assert.equal(findBottomLeftValue(makeTree(values)), 4095);
});

test("long chain", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, i);
    assert.equal(findBottomLeftValue(makeTree(values)), 999);
});
