import assert from "node:assert/strict";
import { test } from "node:test";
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
