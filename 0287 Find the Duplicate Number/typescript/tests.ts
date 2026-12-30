import assert from "node:assert/strict";
import { test } from "node:test";
import { findDuplicate } from "./main.ts";

test("examples", () => {
    assert.equal(findDuplicate([1, 3, 4, 2, 2]), 2);
    assert.equal(findDuplicate([3, 1, 3, 4, 2]), 3);
    assert.equal(findDuplicate([3, 3, 3, 3, 3]), 3);
});

test("edges", () => {
    assert.equal(findDuplicate([1, 1]), 1);
    assert.equal(findDuplicate([2, 5, 9, 6, 9, 3, 8, 9, 7, 1]), 9);
    assert.equal(findDuplicate([4, 1, 2, 4, 3]), 4); // At both ends
});
