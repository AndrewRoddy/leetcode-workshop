import assert from "node:assert/strict";
import { test } from "node:test";
import { nextGreaterElements } from "./main.ts";

test("examples", () => {
    assert.deepEqual(nextGreaterElements([1, 2, 1]), [2, -1, 2]);
    assert.deepEqual(nextGreaterElements([1, 2, 3, 4, 3]), [2, 3, 4, -1, 4]);
});

test("edges", () => {
    assert.deepEqual(nextGreaterElements([5]), [-1]);
    assert.deepEqual(nextGreaterElements([3, 3, 3]), [-1, -1, -1]);
    assert.deepEqual(nextGreaterElements([5, 4, 3, 2, 1]), [-1, 5, 5, 5, 5]);
    assert.deepEqual(nextGreaterElements([-2, -1]), [-1, -1]); // The first answer really is the number -1
});
