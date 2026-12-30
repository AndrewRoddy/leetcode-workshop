import assert from "node:assert/strict";
import { test } from "node:test";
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
