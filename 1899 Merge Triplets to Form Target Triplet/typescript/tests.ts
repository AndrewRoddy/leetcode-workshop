import assert from "node:assert/strict";
import { test } from "node:test";
import { mergeTriplets } from "./main.ts";

test("examples", () => {
    assert.equal(mergeTriplets([[2, 5, 3], [1, 8, 4], [1, 7, 5]], [2, 7, 5]), true);
    assert.equal(mergeTriplets([[3, 4, 5], [4, 5, 6]], [3, 2, 5]), false);
    assert.equal(mergeTriplets([[2, 5, 3], [2, 3, 4], [1, 2, 5], [5, 2, 3]], [5, 5, 5]), true);
});

test("edges", () => {
    assert.equal(mergeTriplets([[1, 2, 3]], [1, 2, 3]), true); // Already there
    assert.equal(mergeTriplets([[1, 2, 3]], [3, 2, 1]), false);
    assert.equal(mergeTriplets([[5, 1, 9], [1, 5, 1], [1, 1, 5]], [5, 5, 5]), false); // The only 5 in front comes with a 9
});

test("more edges", () => {
    assert.equal(mergeTriplets([[1, 1, 1], [5, 1, 1], [1, 5, 1]], [5, 5, 1]), true);
    assert.equal(mergeTriplets([[3, 5, 1], [10, 5, 7]], [3, 5, 7]), false); // The only 7 comes with a 10
    assert.equal(mergeTriplets([[2, 2, 2]], [1, 1, 1]), false);
});

test("biggest", () => {
    // 100,000 triplets, the most LeetCode allows
    const triplets = Array.from({ length: 100000 }, (_, i) => [1, 1, i % 999 + 1]);
    assert.equal(mergeTriplets(triplets, [1, 1, 999]), true);
});

test("biggest no match", () => {
    const triplets = Array.from({ length: 100000 }, (_, i) => [1, 1, i % 999 + 1]);
    assert.equal(mergeTriplets(triplets, [2, 1, 999]), false);
});
