import assert from "node:assert/strict";
import { test } from "node:test";
import { maxProfit } from "./main.ts";

test("examples", () => {
    assert.equal(maxProfit([7, 1, 5, 3, 6, 4]), 7);
    assert.equal(maxProfit([1, 2, 3, 4, 5]), 4);
    assert.equal(maxProfit([7, 6, 4, 3, 1]), 0);
});

test("edges", () => {
    assert.equal(maxProfit([5]), 0);
    assert.equal(maxProfit([3, 3, 3]), 0);
    assert.equal(maxProfit([1, 9, 1, 9]), 16);
});
