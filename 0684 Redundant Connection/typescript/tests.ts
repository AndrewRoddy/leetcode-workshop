import assert from "node:assert/strict";
import { test } from "node:test";
import { findRedundantConnection } from "./main.ts";

test("examples", () => {
    assert.deepEqual(findRedundantConnection([[1, 2], [1, 3], [2, 3]]), [2, 3]);
    assert.deepEqual(findRedundantConnection([[1, 2], [2, 3], [3, 4], [1, 4], [1, 5]]), [1, 4]);
});

test("edges", () => {
    assert.deepEqual(findRedundantConnection([[3, 4], [1, 2], [2, 4], [3, 5], [2, 5]]), [2, 5]);
    assert.deepEqual(findRedundantConnection([[2, 3], [1, 2], [1, 3], [3, 4], [4, 5]]), [1, 3]); // The loop isn't at the end
});

test("more edges", () => {
    assert.deepEqual(findRedundantConnection([[1, 2], [1, 3], [1, 4], [3, 4], [4, 5]]), [3, 4]);
    assert.deepEqual(findRedundantConnection([[1, 4], [3, 4], [1, 3], [1, 2], [4, 5]]), [1, 3]);
    assert.deepEqual(findRedundantConnection([[2, 3], [2, 5], [1, 5], [2, 4], [1, 4]]), [1, 4]);
});

test("biggest", () => {
    // 1000 nodes in one big loop, the most LeetCode allows
    const edges = Array.from({ length: 1000 }, (_, i) => [i < 999 ? i + 1 : 1, i < 999 ? i + 2 : 1000]);
    assert.deepEqual(findRedundantConnection(edges), [1, 1000]);
});
