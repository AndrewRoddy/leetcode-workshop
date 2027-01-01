import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { moveZeroes } from "./main.ts";

// Returns nums after it was changed in place
function run(nums: number[]): number[] {
    moveZeroes(nums);
    return nums;
}

test("examples", () => {
    assert.deepEqual(run([0, 1, 0, 3, 12]), [1, 3, 12, 0, 0]);
    assert.deepEqual(run([0]), [0]);
});

test("edges", () => {
    assert.deepEqual(run([1, 2, 3]), [1, 2, 3]);
    assert.deepEqual(run([0, 0, 1]), [1, 0, 0]);
    assert.deepEqual(run([4, 0]), [4, 0]);
    assert.deepEqual(run([-1, 0, -2, 0, -1]), [-1, -2, -1, 0, 0]);
});

test("more edges", () => {
    assert.deepEqual(run([0, 0]), [0, 0]);
    assert.deepEqual(run([0, 0, 1, 0, 0, 2]), [1, 2, 0, 0, 0, 0]); // Several zeros in a row
});

test("biggest", () => {
    // 10,000 numbers, the most LeetCode allows. Every other one is a zero
    const nums = Array.from({ length: 10000 }, (_, i) => i % 2 === 1 ? i : 0);
    const expected = Array.from({ length: 10000 }, (_, i) => i < 5000 ? i * 2 + 1 : 0);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(run(nums), expected));
});
