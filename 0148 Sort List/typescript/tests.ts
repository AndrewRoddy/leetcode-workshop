import assert from "node:assert/strict";
import { test } from "node:test";
import { listValues, makeList } from "./linked-list.ts";
import { sortList } from "./main.ts";

test("examples", () => {
    assert.deepEqual(listValues(sortList(makeList([4, 2, 1, 3]))), [1, 2, 3, 4]);
    assert.deepEqual(listValues(sortList(makeList([-1, 5, 3, 4, 0]))), [-1, 0, 3, 4, 5]);
    assert.deepEqual(listValues(sortList(makeList([]))), []);
});

test("edges", () => {
    assert.deepEqual(listValues(sortList(makeList([1]))), [1]);
    assert.deepEqual(listValues(sortList(makeList([2, 1]))), [1, 2]);
    assert.deepEqual(listValues(sortList(makeList([3, 1, 3, 1, 2]))), [1, 1, 2, 3, 3]); // Repeats
    assert.deepEqual(listValues(sortList(makeList([5, 4, 3, 2, 1]))), [1, 2, 3, 4, 5]);
});
