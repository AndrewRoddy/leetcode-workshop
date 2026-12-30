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
