import assert from "node:assert/strict";
import { test } from "node:test";
import { uniquePaths } from "./main.ts";

test("examples", () => {
    assert.equal(uniquePaths(3, 7), 28);
    assert.equal(uniquePaths(3, 2), 3);
});

test("edges", () => {
    assert.equal(uniquePaths(1, 1), 1);
    assert.equal(uniquePaths(1, 100), 1); // One row
    assert.equal(uniquePaths(10, 10), 48620);
    assert.equal(uniquePaths(16, 16), 155117520); // Too slow without saving earlier answers
});
