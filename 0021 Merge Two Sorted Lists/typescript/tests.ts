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

test("more edges", () => {
    assert.deepEqual(listValues(mergeTwoLists(makeList([-5]), makeList([1, 2, 4]))), [-5, 1, 2, 4]);
    assert.deepEqual(listValues(mergeTwoLists(makeList([1, 1, 5]), makeList([2, 3]))), [1, 1, 2, 3, 5]);
});

test("biggest", () => {
    // 50 nodes each, the most LeetCode allows. They take turns
    const values1 = Array.from({ length: 50 }, (_, i) => i * 2 - 50);
    const values2 = Array.from({ length: 50 }, (_, i) => i * 2 - 49);
    const expected = Array.from({ length: 100 }, (_, i) => i - 50);
    assert.deepEqual(listValues(mergeTwoLists(makeList(values1), makeList(values2))), expected);
});
