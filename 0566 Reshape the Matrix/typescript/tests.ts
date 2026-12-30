import assert from "node:assert/strict";
import { test } from "node:test";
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
