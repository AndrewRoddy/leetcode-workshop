import assert from "node:assert/strict";
import { test } from "node:test";
import { twoSum } from "./main.ts";

// The answer can be in any order, so check the indexes instead of comparing exactly
function isValid(nums: number[], target: number): boolean {
    const result = twoSum([...nums], target);
    return result.length === 2
        && result[0] !== result[1]
        && result.every((i) => i in nums)
        && nums[result[0]] + nums[result[1]] === target;
}

test("examples", () => {
    assert.ok(isValid([2, 7, 11, 15], 9));
    assert.ok(isValid([3, 2, 4], 6)); // Can't use the 3 twice
    assert.ok(isValid([3, 3], 6));
});

test("negatives and zeros", () => {
    assert.ok(isValid([-1, -2, -3, -4, -5], -8));
    assert.ok(isValid([0, 4, 3, 0], 0));
});

test("more edges", () => {
    assert.ok(isValid([1000000000, 3, -1000000000, 5], 0));
    assert.ok(isValid([5, 1, 2, 5], 10)); // The same number at both ends
});

test("biggest", () => {
    // 10,000 numbers, the most LeetCode allows. Only the last two work
    const nums = Array.from({ length: 10000 }, (_, i) => i * 2);
    assert.ok(isValid(nums, 39994));
});
