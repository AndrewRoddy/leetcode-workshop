import assert from "node:assert/strict";
import { test } from "node:test";
import { eventualSafeNodes } from "./main.ts";

test("examples", () => {
    assert.deepEqual(eventualSafeNodes([[1, 2], [2, 3], [5], [0], [5], [], []]), [2, 4, 5, 6]);
    assert.deepEqual(eventualSafeNodes([[1, 2, 3, 4], [1, 2], [3, 4], [0, 4], []]), [4]);
});

test("edges", () => {
    assert.deepEqual(eventualSafeNodes([[]]), [0]);
    assert.deepEqual(eventualSafeNodes([[0]]), []); // Leads to itself
    assert.deepEqual(eventualSafeNodes([[1], [2], []]), [0, 1, 2]);
    assert.deepEqual(eventualSafeNodes([[1], [0], [0]]), []); // 2 leads into a loop
});

test("more edges", () => {
    assert.deepEqual(eventualSafeNodes([[1], [1], []]), [2]);
    assert.deepEqual(eventualSafeNodes([[], [0, 2, 3, 4], [3], [4], []]), [0, 1, 2, 3, 4]);
    assert.deepEqual(eventualSafeNodes([[1, 2], [], [0]]), [1]); // One safe way out isn't enough
});

test("biggest", () => {
    // 10,000 nodes, the most LeetCode allows. They form loops of 100
    const graph = Array.from({ length: 10000 }, (_, i) => [i % 100 === 99 ? i - 99 : i + 1]);
    assert.deepEqual(eventualSafeNodes(graph), []);
});

test("self loop", () => {
    // Only the last node leads to itself, and everyone else leads to it
    const graph = Array.from({ length: 1000 }, (_, i) => [i < 999 ? i + 1 : 999]);
    assert.deepEqual(eventualSafeNodes(graph), []);
});
