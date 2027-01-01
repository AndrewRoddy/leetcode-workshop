import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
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

test("more edges", () => {
    assert.deepEqual(listValues(sortList(makeList([0, -1, 0, -2]))), [-2, -1, 0, 0]);
    assert.deepEqual(listValues(sortList(makeList([1, 2, 3]))), [1, 2, 3]); // Already sorted
});

test("biggest", () => {
    // 50,000 nodes, the most LeetCode allows, in the opposite order
    // Comparing every pair takes over a billion steps
    const values = Array.from({ length: 50000 }, (_, i) => 50000 - i);
    const expected = Array.from({ length: 50000 }, (_, i) => i + 1);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(listValues(sortList(makeList(values))), expected));
});

test("biggest repeats", () => {
    // Only five different numbers
    const values = Array.from({ length: 50000 }, (_, i) => i % 5);
    const expected = Array.from({ length: 50000 }, (_, i) => Math.floor(i / 10000));
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(listValues(sortList(makeList(values))), expected));
});
