import assert from "node:assert/strict";
import { test } from "node:test";
import { searchInsert } from "./main.ts";

test("examples", () => {
    assert.equal(searchInsert([1, 3, 5, 6], 5), 2);
    assert.equal(searchInsert([1, 3, 5, 6], 2), 1);
    assert.equal(searchInsert([1, 3, 5, 6], 7), 4);
});

test("edges", () => {
    assert.equal(searchInsert([1, 3, 5, 6], 0), 0); // At the start
    assert.equal(searchInsert([1], 1), 0);
    assert.equal(searchInsert([1], 2), 1);
    assert.equal(searchInsert([-5, -2, 0, 4, 9], 4), 3);
});
