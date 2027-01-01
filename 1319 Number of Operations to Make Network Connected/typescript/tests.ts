import assert from "node:assert/strict";
import { test } from "node:test";
import { makeConnected } from "./main.ts";

test("examples", () => {
    assert.equal(makeConnected(4, [[0, 1], [0, 2], [1, 2]]), 1);
    assert.equal(makeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2], [1, 3]]), 2);
    assert.equal(makeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2]]), -1);
});

test("edges", () => {
    assert.equal(makeConnected(2, [[0, 1]]), 0); // Already connected
    assert.equal(makeConnected(5, [[0, 1], [0, 2], [3, 4], [2, 3]]), 0);
    assert.equal(makeConnected(3, [[0, 1]]), -1);
});

test("more edges", () => {
    assert.equal(makeConnected(6, [[0, 1], [0, 2], [3, 4], [3, 5], [4, 5]]), 1); // The spare cable is in the second group
    assert.equal(makeConnected(5, [[0, 1], [0, 2], [1, 2]]), -1); // One short
    assert.equal(makeConnected(4, [[2, 3], [1, 2], [1, 3]]), 1); // 0 has no cables
});

test("biggest", () => {
    // 100,000 computers, the most LeetCode allows. All but the last are connected to the first
    // There are no spare cables
    const connections = Array.from({ length: 99998 }, (_, i) => [0, i + 1]);
    assert.equal(makeConnected(100000, connections), -1);
});

test("biggest connected", () => {
    const connections = Array.from({ length: 99999 }, (_, i) => [0, i + 1]);
    assert.equal(makeConnected(100000, connections), 0);
});
