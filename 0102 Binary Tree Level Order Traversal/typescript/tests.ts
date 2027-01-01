import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { levelOrder } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(levelOrder(makeTree([3, 9, 20, null, null, 15, 7])), [[3], [9, 20], [15, 7]]);
    assert.deepEqual(levelOrder(makeTree([1])), [[1]]);
    assert.deepEqual(levelOrder(makeTree([])), []);
});

test("edges", () => {
    assert.deepEqual(levelOrder(makeTree([1, 2, 3, 4, null, null, 5])), [[1], [2, 3], [4, 5]]); // 4 and 5 have different parents
    assert.deepEqual(levelOrder(makeTree([1, null, 2, null, 3])), [[1], [2], [3]]);
});

test("more edges", () => {
    assert.deepEqual(levelOrder(makeTree([1, 2, 3, 4, 5, 6, 7])), [[1], [2, 3], [4, 5, 6, 7]]);
    assert.deepEqual(levelOrder(makeTree([0, -1, null, null, 2])), [[0], [-1], [2]]);
});

test("long chain", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, i);
    const expected = Array.from({ length: 1000 }, (_, i) => [i]);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(levelOrder(makeTree(values)), expected));
});
