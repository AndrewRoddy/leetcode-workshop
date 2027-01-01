import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { intersect } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(intersect([1, 2, 2, 1], [2, 2])), sorted([2, 2]));
    assert.deepEqual(sorted(intersect([4, 9, 5], [9, 4, 9, 8, 4])), sorted([4, 9]));
});

test("edges", () => {
    assert.deepEqual(sorted(intersect([1], [2])), sorted([]));
    assert.deepEqual(sorted(intersect([3], [3])), sorted([3]));
    assert.deepEqual(sorted(intersect([1, 1, 1], [1, 1])), sorted([1, 1]));
    assert.deepEqual(sorted(intersect([10, 2, 10], [10, 10, 2])), sorted([2, 10, 10]));
});

test("more edges", () => {
    assert.deepEqual(sorted(intersect([1, 2, 2, 3], [2, 3, 3])), sorted([2, 3]));
});

test("biggest", () => {
    // 1000 numbers each, the most LeetCode allows, in opposite orders
    const nums1 = Array.from({ length: 1000 }, (_, i) => i);
    const nums2 = Array.from({ length: 1000 }, (_, i) => 999 - i);
    const expected = Array.from({ length: 1000 }, (_, i) => i);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(sorted(intersect(nums1, nums2)), sorted(expected)));
});

test("many repeats", () => {
    // 100 of each digit, and 50 of each digit up to 4
    const nums1 = Array.from({ length: 1000 }, (_, i) => i % 10);
    const nums2 = Array.from({ length: 250 }, (_, i) => i % 5);
    const expected = Array.from({ length: 250 }, (_, i) => Math.floor(i / 50));
    assert.deepEqual(sorted(intersect(nums1, nums2)), sorted(expected));
});
