import assert from "node:assert/strict";
import { test } from "node:test";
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
