import assert from "node:assert/strict";
import { test } from "node:test";
import { maxAreaOfIsland } from "./main.ts";

test("examples", () => {
    assert.equal(maxAreaOfIsland([[1, 1, 0], [0, 1, 0], [0, 0, 1]]), 3);
    assert.equal(maxAreaOfIsland([[0, 0, 0, 0, 0, 0, 0, 0]]), 0);
});

test("leetcode example", () => {
    assert.equal(maxAreaOfIsland([[0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0]]), 6);
});

test("edges", () => {
    assert.equal(maxAreaOfIsland([[1]]), 1);
    assert.equal(maxAreaOfIsland([[1, 1], [1, 1]]), 4);
    assert.equal(maxAreaOfIsland([[1, 1, 1], [1, 0, 1], [1, 1, 1]]), 8); // A ring
});

test("more edges", () => {
    assert.equal(maxAreaOfIsland([[1, 0], [0, 1]]), 1); // Corners don't count
    assert.equal(maxAreaOfIsland([[1, 1, 0, 1, 1, 1]]), 3); // The biggest isn't first
    assert.equal(maxAreaOfIsland([[1, 0, 1], [1, 1, 1]]), 5);
});

test("biggest", () => {
    // 50 by 50, the most LeetCode allows. All one island
    const grid: number[][] = Array.from({ length: 50 }, () => Array(50).fill(1));
    assert.equal(maxAreaOfIsland(grid), 2500);
});

test("checkerboard", () => {
    // No island is bigger than one square
    const grid = Array.from({ length: 50 }, (_, row) => Array.from({ length: 50 }, (_, column) => (row + column) % 2));
    assert.equal(maxAreaOfIsland(grid), 1);
});
