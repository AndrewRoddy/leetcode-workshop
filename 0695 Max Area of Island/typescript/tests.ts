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
