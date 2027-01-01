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

test("more edges", () => {
    assert.equal(maxProfit([1, 5, 4, 9], 2), 6); // Better to keep it than to pay the fee twice
    assert.equal(maxProfit([1, 4, 6, 2, 8, 3, 10, 14], 3), 13);
    assert.equal(maxProfit([2, 1, 4, 4, 2, 3, 2, 5, 1, 2], 1), 4);
});

test("biggest", () => {
    // 50,000 prices, the most LeetCode allows. 25,000 trades make 49,997 each
    const prices = Array.from({ length: 50000 }, (_, i) => i % 2 === 0 ? 1 : 49999);
    assert.equal(maxProfit(prices, 1), 1249925000);
});

test("biggest climbing", () => {
    // One trade, from the first day to the last
    const prices = Array.from({ length: 49999 }, (_, i) => i + 1);
    assert.equal(maxProfit(prices, 9), 49989);
});
