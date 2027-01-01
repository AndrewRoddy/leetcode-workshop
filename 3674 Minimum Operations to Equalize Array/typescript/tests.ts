import assert from "node:assert/strict";
import { test } from "node:test";
import { minOperations } from "./main.ts";

test("examples", () => {
    assert.equal(minOperations([1, 2]), 1);
    assert.equal(minOperations([5, 5, 5]), 0);
});

test("edges", () => {
    assert.equal(minOperations([7]), 0);
    assert.equal(minOperations([1, 2, 1]), 1); // First and last match, middle doesn't
    assert.equal(minOperations([4, 4, 4, 5]), 1);
    assert.equal(minOperations([1, 2, 3]), 1); // One operation is enough, however many are different
    assert.equal(minOperations([1, 2, 2]), 1);
});

test("biggest", () => {
    // 100 numbers, the most LeetCode allows
    assert.equal(minOperations(Array.from({ length: 100 }, (_, i) => i + 1)), 1);
    assert.equal(minOperations(Array(100).fill(100000)), 0);
});
