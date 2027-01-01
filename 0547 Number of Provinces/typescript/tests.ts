import assert from "node:assert/strict";
import { test } from "node:test";
import { findCircleNum } from "./main.ts";

test("examples", () => {
    assert.equal(findCircleNum([[1, 1, 0], [1, 1, 0], [0, 0, 1]]), 2);
    assert.equal(findCircleNum([[1, 0, 0], [0, 1, 0], [0, 0, 1]]), 3);
});

test("edges", () => {
    assert.equal(findCircleNum([[1]]), 1);
    assert.equal(findCircleNum([[1, 0, 0, 1], [0, 1, 1, 0], [0, 1, 1, 1], [1, 0, 1, 1]]), 1); // 0 reaches 1 through 3 and 2
    assert.equal(findCircleNum([[1, 1], [1, 1]]), 1);
});

test("more edges", () => {
    assert.equal(findCircleNum([[1, 0, 1], [0, 1, 0], [1, 0, 1]]), 2);
    assert.equal(findCircleNum([[1, 1, 0, 0], [1, 1, 0, 0], [0, 0, 1, 1], [0, 0, 1, 1]]), 2);
});

test("biggest", () => {
    // 200 cities, the most LeetCode allows. None are connected
    const isConnected = Array.from({ length: 200 }, (_, row) => Array.from({ length: 200 }, (_, column) => row === column ? 1 : 0));
    assert.equal(findCircleNum(isConnected), 200);
});

test("biggest line", () => {
    // Each city is only connected to the ones next to it
    const isConnected = Array.from({ length: 200 }, (_, row) => Array.from({ length: 200 }, (_, column) => row - column < 2 && column - row < 2 ? 1 : 0));
    assert.equal(findCircleNum(isConnected), 1);
});
