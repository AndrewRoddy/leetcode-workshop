import assert from "node:assert/strict";
import { test } from "node:test";
import { searchInsert } from "./main.ts";

test("examples", () => {
    assert.equal(searchInsert([1, 3, 5, 6], 5), 2);
    assert.equal(searchInsert([1, 3, 5, 6], 2), 1);
    assert.equal(searchInsert([1, 3, 5, 6], 7), 4);
});

test("edges", () => {
    assert.equal(searchInsert([1, 3, 5, 6], 0), 0); // At the start
    assert.equal(searchInsert([1], 1), 0);
    assert.equal(searchInsert([1], 2), 1);
    assert.equal(searchInsert([-5, -2, 0, 4, 9], 4), 3);
});

test("more edges", () => {
    assert.equal(searchInsert([1, 3], 2), 1);
    assert.equal(searchInsert([1, 3, 5], 1), 0);
    assert.equal(searchInsert([1, 3, 5], 5), 2);
    assert.equal(searchInsert([-10000, 10000], 0), 1);
});

test("biggest", () => {
    // 10,000 numbers, the most LeetCode allows
    const nums = Array.from({ length: 10000 }, (_, i) => i * 2 - 10000);
    assert.equal(searchInsert(nums, 9998), 9999);
});

test("biggest missing", () => {
    // 1 isn't there, but it would go right after the 0
    const nums = Array.from({ length: 10000 }, (_, i) => i * 2 - 10000);
    assert.equal(searchInsert(nums, 1), 5001);
});
