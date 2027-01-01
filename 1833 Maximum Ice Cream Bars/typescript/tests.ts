import assert from "node:assert/strict";
import { test } from "node:test";
import { maxIceCream } from "./main.ts";

test("examples", () => {
    assert.equal(maxIceCream([1, 3, 2, 4, 1], 7), 4);
    assert.equal(maxIceCream([10, 6, 8, 7, 7, 8], 5), 0);
    assert.equal(maxIceCream([1, 6, 3, 1, 2, 5], 20), 6);
});

test("edges", () => {
    assert.equal(maxIceCream([5], 5), 1);
    assert.equal(maxIceCream([5, 1], 5), 1);
    assert.equal(maxIceCream([100000, 100000, 100000], 250000), 2);
});

test("more edges", () => {
    assert.equal(maxIceCream([3, 3, 3], 8), 2);
    assert.equal(maxIceCream([1, 1, 1, 1], 10), 4); // Coins left over
});

test("biggest", () => {
    // 100,000 bars, the most LeetCode allows, from most to least expensive
    // 1 + 2 + ... + 14141 is exactly 99991011
    const costs = Array.from({ length: 100000 }, (_, i) => 100000 - i);
    assert.equal(maxIceCream(costs, 99991011), 14141);
});

test("one coin short", () => {
    const costs = Array.from({ length: 100000 }, (_, i) => 100000 - i);
    assert.equal(maxIceCream(costs, 99991010), 14140);
});
