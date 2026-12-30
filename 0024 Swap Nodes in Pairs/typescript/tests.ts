import assert from "node:assert/strict";
import { test } from "node:test";
import { listValues, makeList } from "./linked-list.ts";
import { swapPairs } from "./main.ts";

test("examples", () => {
    assert.deepEqual(listValues(swapPairs(makeList([1, 2, 3, 4]))), [2, 1, 4, 3]);
    assert.deepEqual(listValues(swapPairs(makeList([]))), []);
    assert.deepEqual(listValues(swapPairs(makeList([1]))), [1]);
    assert.deepEqual(listValues(swapPairs(makeList([1, 2, 3]))), [2, 1, 3]);
});

test("edges", () => {
    assert.deepEqual(listValues(swapPairs(makeList([1, 2]))), [2, 1]);
    assert.deepEqual(listValues(swapPairs(makeList([5, 5, 6, 7, 8, 9]))), [5, 5, 7, 6, 9, 8]);
});
