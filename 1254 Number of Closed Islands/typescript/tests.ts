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
