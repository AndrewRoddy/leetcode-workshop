import assert from "node:assert/strict";
import { test } from "node:test";
import { averageOfLevels } from "./main.ts";
import { makeTree } from "./tree.ts";

// Decimals can be off by a tiny amount
function isClose(a: number[], b: number[]): boolean {
    return a.length === b.length && a.every((num, i) => Math.abs(num - b[i]) < 1e-5);
}

test("examples", () => {
    assert.ok(isClose(averageOfLevels(makeTree([3, 9, 20, null, null, 15, 7])), [3, 14.5, 11]));
    assert.ok(isClose(averageOfLevels(makeTree([3, 9, 20, 15, 7])), [3, 14.5, 11]));
});

test("edges", () => {
    assert.ok(isClose(averageOfLevels(makeTree([5])), [5]));
    assert.ok(isClose(averageOfLevels(makeTree([1, -1, -2])), [1, -1.5]));
    assert.ok(isClose(averageOfLevels(makeTree([1, 2147483647, 2147483647])), [1, 2147483647])); // The sum doesn't fit in 32 bits
});

test("big", () => {
    // A full tree with 13 levels and 8191 nodes, close to LeetCode's limit of 10000
    // Each level goes from its first number to one less than double that, like 4 to 7
    const counting = Array.from({ length: 8191 }, (_, i) => i + 1);
    const averages = Array.from({ length: 13 }, (_, level) => (2 ** level + 2 ** (level + 1) - 1) / 2);
    assert.ok(isClose(averageOfLevels(makeTree(counting)), averages));

    // The biggest and smallest values allowed
    assert.ok(isClose(averageOfLevels(makeTree(Array(8191).fill(2147483647))), Array(13).fill(2147483647)));
    assert.ok(isClose(averageOfLevels(makeTree(Array(8191).fill(-2147483648))), Array(13).fill(-2147483648)));
});
