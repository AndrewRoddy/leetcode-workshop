import assert from "node:assert/strict";
import { test } from "node:test";
import { countNegatives } from "./main.ts";

test("examples", () => {
    assert.equal(countNegatives([[4, 3, 2, -1], [3, 2, 1, -1], [1, 1, -1, -2], [-1, -1, -2, -3]]), 8);
    assert.equal(countNegatives([[3, 2], [1, 0]]), 0);
});

test("edges", () => {
    assert.equal(countNegatives([[-1]]), 1);
    assert.equal(countNegatives([[0]]), 0);
    assert.equal(countNegatives([[5, 1, 0, -5]]), 1); // One row
    assert.equal(countNegatives([[2], [-1], [-1]]), 2); // One column
    assert.equal(countNegatives([[-1, -2], [-3, -4]]), 4);
});

test("biggest", () => {
    // 100 by 100, the most LeetCode allows. Row 0 has no negatives, row 1 has one, and so on
    const grid = Array.from({ length: 100 }, (_, row) => Array.from({ length: 100 }, (_, column) => 99 - row - column));
    assert.equal(countNegatives(grid), 4950);
    assert.equal(countNegatives(Array.from({ length: 100 }, () => Array(100).fill(-100))), 10000);
});
