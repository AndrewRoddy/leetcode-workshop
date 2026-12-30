import assert from "node:assert/strict";
import { test } from "node:test";
import { kthSmallest } from "./main.ts";

test("examples", () => {
    assert.equal(kthSmallest([[1, 5, 9], [10, 11, 13], [12, 13, 15]], 8), 13);
    assert.equal(kthSmallest([[-5]], 1), -5);
});

test("edges", () => {
    assert.equal(kthSmallest([[1, 2], [1, 3]], 2), 1); // A repeat
    assert.equal(kthSmallest([[1, 2], [1, 3]], 4), 3); // The largest
    assert.equal(kthSmallest([[-9, -4, 0], [-7, 2, 5], [1, 3, 8]], 5), 1);
});
