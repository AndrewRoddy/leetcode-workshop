import assert from "node:assert/strict";
import { test } from "node:test";
import { minPathSum } from "./main.ts";

test("examples", () => {
    assert.equal(minPathSum([[1, 3, 1], [1, 5, 1], [4, 2, 1]]), 7);
    assert.equal(minPathSum([[1, 2, 3], [4, 5, 6]]), 12);
});

test("edges", () => {
    assert.equal(minPathSum([[5]]), 5);
    assert.equal(minPathSum([[1, 2, 3]]), 6); // One row
    assert.equal(minPathSum([[1], [2], [3]]), 6); // One column
    assert.equal(minPathSum([[1, 1, 9], [9, 1, 9], [9, 1, 1]]), 5);
});

test("more edges", () => {
    assert.equal(minPathSum([[1, 2, 1], [1, 9, 1], [1, 9, 1]]), 6); // Down looks better at first
    assert.equal(minPathSum([[0, 0], [0, 0]]), 0);
    assert.equal(minPathSum([[1, 2], [1, 1]]), 3);
});

test("biggest", () => {
    // 200 by 200, the most LeetCode allows. Too slow without saving earlier answers
    const grid: number[][] = Array.from({ length: 200 }, () => Array(200).fill(1));
    assert.equal(minPathSum(grid), 399);
});
