import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
import { getAllElements } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.deepEqual(getAllElements(makeTree([2, 1, 4]), makeTree([1, 0, 3])), [0, 1, 1, 2, 3, 4]);
    assert.deepEqual(getAllElements(makeTree([1, null, 8]), makeTree([8, 1])), [1, 1, 8, 8]);
});

test("edges", () => {
    assert.deepEqual(getAllElements(makeTree([]), makeTree([])), []);
    assert.deepEqual(getAllElements(makeTree([]), makeTree([5, 1, 7])), [1, 5, 7]);
    assert.deepEqual(getAllElements(makeTree([0, -10, 10]), makeTree([])), [-10, 0, 10]);
    assert.deepEqual(getAllElements(makeTree([2, 1, 3]), makeTree([5, 4, 6])), [1, 2, 3, 4, 5, 6]);
});

test("more edges", () => {
    assert.deepEqual(getAllElements(makeTree([0]), makeTree([0])), [0, 0]); // The same number in both
    assert.deepEqual(getAllElements(makeTree([5, 1, 9]), makeTree([6, 2, 7])), [1, 2, 5, 6, 7, 9]);
});

test("long chains", () => {
    // 1000 nodes each. One has the even numbers, the other has the odd ones
    const values1: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values1.push(null, i * 2);
    const values2: (number | null)[] = [1];
    for (let i = 1; i < 1000; i++) values2.push(null, i * 2 + 1);
    const expected = Array.from({ length: 2000 }, (_, i) => i);
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(getAllElements(makeTree(values1), makeTree(values2)), expected));
});
