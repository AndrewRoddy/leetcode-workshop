import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { makeList } from "./linked-list.ts";
import { nextLargerNodes } from "./main.ts";

test("examples", () => {
    assert.deepEqual(nextLargerNodes(makeList([2, 1, 5])), [5, 5, 0]);
    assert.deepEqual(nextLargerNodes(makeList([2, 7, 4, 3, 5])), [7, 0, 5, 5, 0]);
});

test("edges", () => {
    assert.deepEqual(nextLargerNodes(makeList([1])), [0]);
    assert.deepEqual(nextLargerNodes(makeList([3, 3, 3])), [0, 0, 0]); // Equal is not larger
    assert.deepEqual(nextLargerNodes(makeList([1, 2, 3])), [2, 3, 0]);
    assert.deepEqual(nextLargerNodes(makeList([3, 2, 1])), [0, 0, 0]);
});

test("more edges", () => {
    assert.deepEqual(nextLargerNodes(makeList([1, 7, 5, 1, 9, 2, 5, 1])), [7, 9, 9, 9, 0, 5, 0, 0]);
    assert.deepEqual(nextLargerNodes(makeList([5, 1, 3, 6])), [6, 3, 6, 0]); // The 3 isn't bigger than the 5
});

test("biggest", () => {
    // 10,000 nodes, the most LeetCode allows. Only the last one is bigger than the rest
    const values = Array.from({ length: 10000 }, (_, i) => i === 9999 ? 20000 : 10000 - i);
    const expected = Array.from({ length: 10000 }, (_, i) => i === 9999 ? 0 : 20000);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(nextLargerNodes(makeList(values)), expected));
});
