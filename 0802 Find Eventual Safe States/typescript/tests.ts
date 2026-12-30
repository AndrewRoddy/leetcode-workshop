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
