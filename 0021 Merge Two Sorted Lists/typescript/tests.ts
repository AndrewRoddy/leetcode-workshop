import assert from "node:assert/strict";
import { test } from "node:test";
import { listValues, makeList } from "./linked-list.ts";
import { mergeTwoLists } from "./main.ts";

test("examples", () => {
    assert.deepEqual(listValues(mergeTwoLists(makeList([1, 2, 4]), makeList([1, 3, 4]))), [1, 1, 2, 3, 4, 4]);
    assert.deepEqual(listValues(mergeTwoLists(makeList([]), makeList([]))), []);
    assert.deepEqual(listValues(mergeTwoLists(makeList([]), makeList([0]))), [0]);
});

test("edges", () => {
    assert.deepEqual(listValues(mergeTwoLists(makeList([5]), makeList([]))), [5]);
    assert.deepEqual(listValues(mergeTwoLists(makeList([1, 2, 3]), makeList([4, 5, 6]))), [1, 2, 3, 4, 5, 6]);
    assert.deepEqual(listValues(mergeTwoLists(makeList([4, 5]), makeList([-3, 1]))), [-3, 1, 4, 5]);
    assert.deepEqual(listValues(mergeTwoLists(makeList([2, 2]), makeList([2]))), [2, 2, 2]);
});
