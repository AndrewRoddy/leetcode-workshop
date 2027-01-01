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

test("more edges", () => {
    assert.equal(findTarget(makeTree([5, 3, 8, 2, 4]), 6), true); // Both are on the left side
    assert.equal(findTarget(makeTree([5, 3, 8, 2, 4]), 16), false); // Can't use the 8 twice
    assert.equal(findTarget(makeTree([0, -3, 4, -5, -1]), -6), true);
});

test("long chain", () => {
    // 998 + 999 works, but there is only one 999
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, i);
    assert.equal(findTarget(makeTree(values), 1997), true);
});

test("long chain no match", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, i);
    assert.equal(findTarget(makeTree(values), 1998), false);
});
