import assert from "node:assert/strict";
import { test } from "node:test";
import { countComponents } from "./main.ts";

test("examples", () => {
    assert.equal(countComponents(5, [[0, 1], [1, 2], [3, 4]]), 2);
    assert.equal(countComponents(5, [[0, 1], [1, 2], [2, 3], [3, 4]]), 1);
});

test("edges", () => {
    assert.equal(countComponents(4, [[2, 3]]), 3);
    assert.equal(countComponents(3, [[0, 1], [0, 2], [1, 2]]), 1); // A loop
    assert.equal(countComponents(4, [[0, 1], [2, 3], [1, 2]]), 1); // The last edge joins two groups
});

test("more edges", () => {
    assert.equal(countComponents(6, [[0, 1], [2, 3], [4, 5]]), 3);
    assert.equal(countComponents(5, [[0, 4], [1, 2], [2, 4]]), 2); // 3 is on its own
});

test("biggest", () => {
    // 2000 nodes, the most LeetCode allows, in pairs
    const edges = Array.from({ length: 1000 }, (_, i) => [i * 2, i * 2 + 1]);
    assert.equal(countComponents(2000, edges), 1000);
});

test("long line", () => {
    const edges = Array.from({ length: 999 }, (_, i) => [i, i + 1]);
    assert.equal(countComponents(1000, edges), 1);
});
