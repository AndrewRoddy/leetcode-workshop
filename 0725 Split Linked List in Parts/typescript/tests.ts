import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { listValues, makeList } from "./linked-list.ts";
import { splitListToParts } from "./main.ts";

test("examples", () => {
    assert.deepEqual(splitListToParts(makeList([1, 2, 3]), 5).map(listValues), [[1], [2], [3], [], []]);
    assert.deepEqual(splitListToParts(makeList([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]), 3).map(listValues), [[1, 2, 3, 4], [5, 6, 7], [8, 9, 10]]);
});

test("edges", () => {
    assert.deepEqual(splitListToParts(makeList([]), 2).map(listValues), [[], []]);
    assert.deepEqual(splitListToParts(makeList([1, 2, 3]), 1).map(listValues), [[1, 2, 3]]);
    assert.deepEqual(splitListToParts(makeList([1, 2, 3, 4]), 2).map(listValues), [[1, 2], [3, 4]]);
    assert.deepEqual(splitListToParts(makeList([1, 2, 3, 4, 5]), 3).map(listValues), [[1, 2], [3, 4], [5]]);
});

test("more edges", () => {
    assert.deepEqual(splitListToParts(makeList([5, 5]), 2).map(listValues), [[5], [5]]);
    assert.deepEqual(splitListToParts(makeList([1, 2, 3, 4, 5, 6, 7]), 3).map(listValues), [[1, 2, 3], [4, 5], [6, 7]]);
    assert.deepEqual(splitListToParts(makeList([0, 1, 2, 3, 4, 5, 6, 7]), 3).map(listValues), [[0, 1, 2], [3, 4, 5], [6, 7]]);
});

test("biggest", () => {
    // 1000 nodes in 50 parts, the most LeetCode allows
    const values = Array.from({ length: 1000 }, (_, i) => i);
    const expected = Array.from({ length: 50 }, (_, row) => Array.from({ length: 20 }, (_, column) => row * 20 + column));
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(splitListToParts(makeList(values), 50).map(listValues), expected));
});
