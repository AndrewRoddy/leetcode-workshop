import assert from "node:assert/strict";
import { test } from "node:test";
import { mincostTickets } from "./main.ts";

test("examples", () => {
    assert.equal(mincostTickets([1, 4, 6, 7, 8, 20], [2, 7, 15]), 11);
    assert.equal(mincostTickets([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 30, 31], [2, 7, 15]), 17);
});

test("edges", () => {
    assert.equal(mincostTickets([5], [2, 7, 15]), 2);
    assert.equal(mincostTickets([5], [9, 3, 7]), 3); // The 7-day pass is cheaper than the 1-day
    assert.equal(mincostTickets([1, 365], [2, 7, 15]), 4);
});

test("more edges", () => {
    assert.equal(mincostTickets([1, 7], [5, 5, 99]), 5); // 7 days covers the 1st to the 7th
    assert.equal(mincostTickets([1, 8], [5, 5, 99]), 10); // But not the 8th
    assert.equal(mincostTickets([1, 30], [9, 9, 9]), 9);
    assert.equal(mincostTickets([1, 31], [9, 9, 9]), 18);
    assert.equal(mincostTickets([1, 2, 3], [5, 20, 4]), 4); // The 30-day pass is the cheapest
});

test("biggest", () => {
    // Every day of the year. Twelve 30-day passes and one 7-day pass
    // Too slow without saving earlier answers
    const days = Array.from({ length: 365 }, (_, i) => i + 1);
    assert.equal(mincostTickets(days, [2, 7, 15]), 187);
});
