import assert from "node:assert/strict";
import { test } from "node:test";
import { reconstructQueue } from "./main.ts";

test("examples", () => {
    assert.deepEqual(reconstructQueue([[7, 0], [4, 4], [7, 1], [5, 0], [6, 1], [5, 2]]), [[5, 0], [7, 0], [5, 2], [6, 1], [4, 4], [7, 1]]);
    assert.deepEqual(reconstructQueue([[6, 0], [5, 0], [4, 0], [3, 2], [2, 2], [1, 4]]), [[4, 0], [5, 0], [2, 2], [3, 2], [1, 4], [6, 0]]);
});

test("edges", () => {
    assert.deepEqual(reconstructQueue([[3, 0]]), [[3, 0]]);
    assert.deepEqual(reconstructQueue([[5, 1], [5, 2], [5, 0]]), [[5, 0], [5, 1], [5, 2]]); // All the same height
    assert.deepEqual(reconstructQueue([[1, 0], [2, 0]]), [[1, 0], [2, 0]]);
});
