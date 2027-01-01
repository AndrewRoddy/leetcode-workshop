import assert from "node:assert/strict";
import { test } from "node:test";
import { closedIsland } from "./main.ts";

test("examples", () => {
    assert.equal(closedIsland([[0, 0, 1, 0, 0], [0, 1, 0, 1, 0], [0, 1, 1, 1, 0]]), 1);
    assert.equal(closedIsland([[1, 1, 1, 1, 1, 1, 1], [1, 0, 0, 0, 0, 0, 1], [1, 0, 1, 1, 1, 0, 1], [1, 0, 1, 0, 1, 0, 1], [1, 0, 1, 1, 1, 0, 1], [1, 0, 0, 0, 0, 0, 1], [1, 1, 1, 1, 1, 1, 1]]), 2);
});

test("leetcode example", () => {
    assert.equal(closedIsland([[1, 1, 1, 1, 1, 1, 1, 0], [1, 0, 0, 0, 0, 1, 1, 0], [1, 0, 1, 0, 1, 1, 1, 0], [1, 0, 0, 0, 0, 1, 0, 1], [1, 1, 1, 1, 1, 1, 1, 0]]), 2);
});

test("edges", () => {
    assert.equal(closedIsland([[0]]), 0); // On the edge
    assert.equal(closedIsland([[1, 1, 1], [1, 0, 1], [1, 1, 1]]), 1);
    assert.equal(closedIsland([[1, 1, 1], [1, 0, 0], [1, 1, 1]]), 0);
});

test("more edges", () => {
    assert.equal(closedIsland([[1, 1, 1, 1], [1, 0, 1, 1], [1, 1, 0, 1], [1, 1, 1, 1]]), 2); // Corners don't count
    assert.equal(closedIsland([[1, 1, 1], [1, 1, 1]]), 0);
    assert.equal(closedIsland([[1, 1, 1, 1], [1, 0, 0, 1], [1, 1, 0, 1], [1, 1, 0, 1]]), 0); // Reaches the edge further down
});

test("biggest", () => {
    // 100 by 100, the most LeetCode allows. A checkerboard, where the ones on the edge don't count
    const grid = Array.from({ length: 100 }, (_, row) => Array.from({ length: 100 }, (_, column) => (row + column) % 2));
    assert.equal(closedIsland(grid), 4802);
});
