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

test("more edges", () => {
    assert.equal(uniquePaths(100, 1), 1); // One column
    assert.equal(uniquePaths(2, 2), 2);
    assert.equal(uniquePaths(7, 3), 28);
    assert.equal(uniquePaths(23, 12), 193536720);
    assert.equal(uniquePaths(51, 9), 1916797311); // Close to the limit of 32 bits
});
