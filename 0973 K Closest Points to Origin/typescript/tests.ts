import assert from "node:assert/strict";
import { test } from "node:test";
import { kClosest } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(kClosest([[1, 3], [-2, 2]], 1)), sorted([[-2, 2]]));
    assert.deepEqual(sorted(kClosest([[3, 3], [5, -1], [-2, 4]], 2)), sorted([[3, 3], [-2, 4]]));
});

test("edges", () => {
    assert.deepEqual(sorted(kClosest([[0, 0]], 1)), sorted([[0, 0]]));
    assert.deepEqual(sorted(kClosest([[1, 1], [2, 2]], 2)), sorted([[1, 1], [2, 2]])); // All of them
    assert.deepEqual(sorted(kClosest([[-10, 0], [0, 1], [5, 5]], 1)), sorted([[0, 1]]));
});

test("more edges", () => {
    assert.deepEqual(sorted(kClosest([[0, 5], [3, 3]], 1)), sorted([[3, 3]])); // 3 + 3 is more than 5, but it is still closer
    assert.deepEqual(sorted(kClosest([[0, 4], [3, 3]], 1)), sorted([[0, 4]])); // 3 is less than 4, but it is further away
    assert.deepEqual(sorted(kClosest([[10000, 10000], [-9999, -9999], [1, -1]], 2)), sorted([[-9999, -9999], [1, -1]]));
});

test("biggest", () => {
    // 10,000 points, the most LeetCode allows, from furthest to closest
    const points = Array.from({ length: 10000 }, (_, i) => [9999 - i, 0]);
    assert.deepEqual(sorted(kClosest(points, 3)), sorted([[0, 0], [1, 0], [2, 0]]));
});
