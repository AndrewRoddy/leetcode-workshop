import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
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

test("more edges", () => {
    assert.deepEqual(largestValues(makeTree([-2147483648])), [-2147483648]); // The smallest number allowed
    assert.deepEqual(largestValues(makeTree([5, 4, 6, 9, null, null, 1])), [5, 6, 9]);
    assert.deepEqual(largestValues(makeTree([1, -9, -8, -7, -6])), [1, -8, -6]);
});

test("big", () => {
    // A full tree with 13 levels
    const values = Array.from({ length: 8191 }, (_, i) => i);
    assert.deepEqual(largestValues(makeTree(values)), [0, 2, 6, 14, 30, 62, 126, 254, 510, 1022, 2046, 4094, 8190]);
});

test("long chain", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, 0 - i);
    const expected = Array.from({ length: 1000 }, (_, i) => 0 - i);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(largestValues(makeTree(values)), expected));
});
