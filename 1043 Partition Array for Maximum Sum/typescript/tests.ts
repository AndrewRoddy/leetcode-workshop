import assert from "node:assert/strict";
import { test } from "node:test";
import { maxSumAfterPartitioning } from "./main.ts";

test("examples", () => {
    assert.equal(maxSumAfterPartitioning([1, 15, 7, 9, 2, 5, 10], 3), 84);
    assert.equal(maxSumAfterPartitioning([1, 4, 1, 5, 7, 3, 6, 1, 9, 9, 3], 4), 83);
    assert.equal(maxSumAfterPartitioning([1], 1), 1);
});

test("edges", () => {
    assert.equal(maxSumAfterPartitioning([3, 1, 2], 1), 6); // Nothing can change
    assert.equal(maxSumAfterPartitioning([1, 2, 9], 3), 27); // One section
    assert.equal(maxSumAfterPartitioning([0, 0], 2), 0);
});
