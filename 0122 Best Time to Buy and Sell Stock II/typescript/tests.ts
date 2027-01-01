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

test("more edges", () => {
    assert.equal(maxProfit([2, 1, 2, 0, 1]), 2);
    assert.equal(maxProfit([3, 3, 5, 0, 0, 3, 1, 4]), 8);
    assert.equal(maxProfit([1, 5, 2, 8]), 10); // Selling in between makes more
});

test("biggest", () => {
    // 30,000 prices, the most LeetCode allows
    const prices = Array.from({ length: 30000 }, (_, i) => i % 2 === 0 ? 0 : 10000);
    assert.equal(maxProfit(prices), 150000000);
});

test("biggest climbing", () => {
    // Goes up by 1 every three days
    const prices = Array.from({ length: 30000 }, (_, i) => Math.floor(i / 3));
    assert.equal(maxProfit(prices), 9999);
});
