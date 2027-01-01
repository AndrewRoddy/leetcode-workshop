import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { nextGreaterElements } from "./main.ts";

test("examples", () => {
    assert.deepEqual(nextGreaterElements([1, 2, 1]), [2, -1, 2]);
    assert.deepEqual(nextGreaterElements([1, 2, 3, 4, 3]), [2, 3, 4, -1, 4]);
});

test("edges", () => {
    assert.deepEqual(nextGreaterElements([5]), [-1]);
    assert.deepEqual(nextGreaterElements([3, 3, 3]), [-1, -1, -1]);
    assert.deepEqual(nextGreaterElements([5, 4, 3, 2, 1]), [-1, 5, 5, 5, 5]);
    assert.deepEqual(nextGreaterElements([-2, -1]), [-1, -1]); // The first answer really is the number -1
});

test("more edges", () => {
    assert.deepEqual(nextGreaterElements([1, 2, 3, 2, 1]), [2, 3, -1, 3, 2]);
    assert.deepEqual(nextGreaterElements([3, 8, 4, 1, 2]), [8, -1, 8, 2, 3]); // The 2 wraps around to the 3
    assert.deepEqual(nextGreaterElements([1000000000, -1000000000]), [-1, 1000000000]);
});

test("biggest", () => {
    // 10,000 numbers, the most LeetCode allows. All but the first wrap around
    const nums = Array.from({ length: 10000 }, (_, i) => 10000 - i);
    const expected = Array.from({ length: 10000 }, (_, i) => i === 0 ? -1 : 10000);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(nextGreaterElements(nums), expected));
});
