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
