import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { matrixReshape } from "./main.ts";

test("examples", () => {
    assert.deepEqual(matrixReshape([[1, 2], [3, 4]], 1, 4), [[1, 2, 3, 4]]);
    assert.deepEqual(matrixReshape([[1, 2], [3, 4]], 2, 4), [[1, 2], [3, 4]]);
});

test("edges", () => {
    assert.deepEqual(matrixReshape([[1, 2], [3, 4]], 4, 1), [[1], [2], [3], [4]]);
    assert.deepEqual(matrixReshape([[1, 2, 3], [4, 5, 6]], 3, 2), [[1, 2], [3, 4], [5, 6]]);
    assert.deepEqual(matrixReshape([[7]], 1, 1), [[7]]);
    assert.deepEqual(matrixReshape([[1, 2, 3]], 1, 2), [[1, 2, 3]]); // Too many numbers
});

test("more edges", () => {
    assert.deepEqual(matrixReshape([[1, 2], [3, 4]], 3, 1), [[1, 2], [3, 4]]); // Too few spots
    assert.deepEqual(matrixReshape([[1, 2], [3, 4], [5, 6]], 2, 3), [[1, 2, 3], [4, 5, 6]]);
});

test("biggest", () => {
    // 100 by 100, the most LeetCode allows
    const mat = Array.from({ length: 100 }, (_, row) => Array.from({ length: 100 }, (_, column) => (row * 100 + column) % 1000));
    const expected = Array.from({ length: 50 }, (_, row) => Array.from({ length: 200 }, (_, column) => (row * 200 + column) % 1000));
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(matrixReshape(mat, 50, 200), expected));
});
