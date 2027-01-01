import assert from "node:assert/strict";
import { test } from "node:test";
import { maxSumAfterPartitioning } from "./main.ts";

test("examples", () => {
    assert.equal(maxSumAfterPartitioning([1, 15, 7, 9, 2, 5, 10], 3), 84);
    assert.equal(maxSumAfterPartitioning([1, 4, 1, 5, 7, 3, 6, 1, 9, 9, 3], 4), 83);
    assert.equal(maxSumAfterPartitioning([1], 1), 1);
});

test("edges", () => {
    assert.equal(maxSumAfterPartitioning([3, 1, 2], 1), 6); // Nothing can change
    assert.equal(maxSumAfterPartitioning([1, 2, 9], 3), 27); // One section
    assert.equal(maxSumAfterPartitioning([0, 0], 2), 0);
});

test("more edges", () => {
    assert.equal(maxSumAfterPartitioning([10, 9, 3, 2], 2), 30); // Two groups of two
    assert.equal(maxSumAfterPartitioning([9, 1, 1, 9], 3), 36); // The big ones go at the ends of different groups
});

test("biggest", () => {
    // 500 numbers, the most LeetCode allows. Too slow without saving earlier answers
    const arr = Array.from({ length: 500 }, (_, i) => 1000);
    assert.equal(maxSumAfterPartitioning(arr, 10), 500000);
});

test("one section", () => {
    // Everything becomes the last number
    const arr = Array.from({ length: 500 }, (_, i) => i + 1);
    assert.equal(maxSumAfterPartitioning(arr, 500), 250000);
});
