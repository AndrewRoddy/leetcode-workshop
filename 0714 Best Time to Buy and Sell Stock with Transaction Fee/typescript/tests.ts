import assert from "node:assert/strict";
import { test } from "node:test";
import { maxProfit } from "./main.ts";

test("examples", () => {
    assert.equal(maxProfit([1, 3, 2, 8, 4, 9], 2), 8);
    assert.equal(maxProfit([1, 3, 7, 5, 10, 3], 3), 6);
});

test("edges", () => {
    assert.equal(maxProfit([5], 1), 0);
    assert.equal(maxProfit([9, 5, 1], 0), 0); // Only goes down
    assert.equal(maxProfit([1, 3], 5), 0); // The fee costs too much
    assert.equal(maxProfit([1, 2, 1, 2], 0), 2);
});
