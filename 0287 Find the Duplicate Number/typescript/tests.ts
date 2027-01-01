import assert from "node:assert/strict";
import { test } from "node:test";
import { findDuplicate } from "./main.ts";

test("examples", () => {
    assert.equal(findDuplicate([1, 3, 4, 2, 2]), 2);
    assert.equal(findDuplicate([3, 1, 3, 4, 2]), 3);
    assert.equal(findDuplicate([3, 3, 3, 3, 3]), 3);
});

test("edges", () => {
    assert.equal(findDuplicate([1, 1]), 1);
    assert.equal(findDuplicate([2, 5, 9, 6, 9, 3, 8, 9, 7, 1]), 9);
    assert.equal(findDuplicate([4, 1, 2, 4, 3]), 4); // At both ends
});

test("more edges", () => {
    assert.equal(findDuplicate([2, 2, 2, 2, 2]), 2);
    assert.equal(findDuplicate([1, 2, 3, 4, 4]), 4);
    assert.equal(findDuplicate([1, 4, 4, 2, 4]), 4); // 3 is missing
});

test("biggest", () => {
    // 100,001 numbers, the most LeetCode allows. Only the last one is a repeat
    // Comparing every pair takes billions of steps
    const nums = Array.from({ length: 100001 }, (_, i) => i < 100000 ? i + 1 : 77777);
    assert.equal(findDuplicate(nums), 77777);
});
