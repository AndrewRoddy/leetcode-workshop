import assert from "node:assert/strict";
import { test } from "node:test";
import { largestValues } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(largestValues(makeTree([1, 3, 2, 5, 3, null, 9])), [1, 3, 9]);
    assert.deepEqual(largestValues(makeTree([1, 2, 3])), [1, 3]);
});

test("edges", () => {
    assert.deepEqual(largestValues(makeTree([])), []);
    assert.deepEqual(largestValues(makeTree([-5])), [-5]);
    assert.deepEqual(largestValues(makeTree([0, -3, -1])), [0, -1]); // A row of negatives
});
