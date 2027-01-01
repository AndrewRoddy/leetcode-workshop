import assert from "node:assert/strict";
import { test } from "node:test";
import { minSetSize } from "./main.ts";

test("examples", () => {
    assert.equal(minSetSize([3, 3, 3, 3, 5, 5, 5, 2, 2, 7]), 2);
    assert.equal(minSetSize([7, 7, 7, 7, 7, 7]), 1);
});

test("edges", () => {
    assert.equal(minSetSize([1, 9]), 1);
    assert.equal(minSetSize([1, 2, 3, 4, 5, 6]), 3); // All different
    assert.equal(minSetSize([1, 1, 2, 3]), 1); // Exactly half
});

test("more edges", () => {
    assert.equal(minSetSize([1, 1, 2, 2, 3, 3, 4, 4, 5, 6]), 3);
    assert.equal(minSetSize([9, 77, 63, 22, 92, 9, 14, 54, 8, 38, 18, 19, 38, 68, 58, 19]), 5);
    assert.equal(minSetSize([1, 2, 2, 2]), 1); // The most common isn't first
});

test("biggest", () => {
    // 100,000 numbers, the most LeetCode allows. All different
    const arr = Array.from({ length: 100000 }, (_, i) => i + 1);
    assert.equal(minSetSize(arr), 50000);
});

test("biggest pairs", () => {
    const arr = Array.from({ length: 100000 }, (_, i) => Math.floor(i / 2) + 1);
    assert.equal(minSetSize(arr), 25000);
});
