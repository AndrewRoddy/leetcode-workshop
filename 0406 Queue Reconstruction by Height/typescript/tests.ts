import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { reconstructQueue } from "./main.ts";

test("examples", () => {
    assert.deepEqual(reconstructQueue([[7, 0], [4, 4], [7, 1], [5, 0], [6, 1], [5, 2]]), [[5, 0], [7, 0], [5, 2], [6, 1], [4, 4], [7, 1]]);
    assert.deepEqual(reconstructQueue([[6, 0], [5, 0], [4, 0], [3, 2], [2, 2], [1, 4]]), [[4, 0], [5, 0], [2, 2], [3, 2], [1, 4], [6, 0]]);
});

test("edges", () => {
    assert.deepEqual(reconstructQueue([[3, 0]]), [[3, 0]]);
    assert.deepEqual(reconstructQueue([[5, 1], [5, 2], [5, 0]]), [[5, 0], [5, 1], [5, 2]]); // All the same height
    assert.deepEqual(reconstructQueue([[1, 0], [2, 0]]), [[1, 0], [2, 0]]);
});

test("more edges", () => {
    assert.deepEqual(reconstructQueue([[2, 0], [1, 1]]), [[2, 0], [1, 1]]);
    assert.deepEqual(reconstructQueue([[9, 0], [7, 0], [1, 9], [3, 0], [2, 7], [5, 3], [6, 0], [3, 4], [6, 2], [5, 2]]), [[3, 0], [6, 0], [7, 0], [5, 2], [3, 4], [5, 3], [6, 2], [2, 7], [9, 0], [1, 9]]);
});

test("biggest", () => {
    // 2000 people, the most LeetCode allows. Nobody has anyone taller in front
    const people = Array.from({ length: 2000 }, (_, i) => [2000 - i, 0]);
    const expected = Array.from({ length: 2000 }, (_, i) => [i + 1, 0]);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(reconstructQueue(people), expected));
});

test("biggest same height", () => {
    const people = Array.from({ length: 2000 }, (_, i) => [5, 1999 - i]);
    const expected = Array.from({ length: 2000 }, (_, i) => [5, i]);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(reconstructQueue(people), expected));
});
