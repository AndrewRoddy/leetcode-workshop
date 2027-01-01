import assert from "node:assert/strict";
import { test } from "node:test";
import { kthSmallest } from "./main.ts";

test("examples", () => {
    assert.equal(kthSmallest([[1, 5, 9], [10, 11, 13], [12, 13, 15]], 8), 13);
    assert.equal(kthSmallest([[-5]], 1), -5);
});

test("edges", () => {
    assert.equal(kthSmallest([[1, 2], [1, 3]], 2), 1); // A repeat
    assert.equal(kthSmallest([[1, 2], [1, 3]], 4), 3); // The largest
    assert.equal(kthSmallest([[-9, -4, 0], [-7, 2, 5], [1, 3, 8]], 5), 1);
});

test("more edges", () => {
    assert.equal(kthSmallest([[1, 3, 5], [6, 7, 12], [11, 14, 14]], 6), 11);
    assert.equal(kthSmallest([[1, 2, 3], [4, 5, 6], [7, 8, 9]], 5), 5);
    assert.equal(kthSmallest([[-1000000000, 0], [0, 1000000000]], 4), 1000000000);
});

test("biggest", () => {
    // 300 by 300, the most LeetCode allows. The 299 is on the diagonal, right in the middle
    const matrix = Array.from({ length: 300 }, (_, row) => Array.from({ length: 300 }, (_, column) => row + column));
    assert.equal(kthSmallest(matrix, 45000), 299);
});

test("biggest last", () => {
    const matrix = Array.from({ length: 300 }, (_, row) => Array.from({ length: 300 }, (_, column) => row + column));
    assert.equal(kthSmallest(matrix, 90000), 598);
});
