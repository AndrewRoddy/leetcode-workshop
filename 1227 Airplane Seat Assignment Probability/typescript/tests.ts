import assert from "node:assert/strict";
import { test } from "node:test";
import { nthPersonGetsNthSeat } from "./main.ts";

// Decimals can be off by a tiny amount
function isClose(a: number, b: number): boolean {
    return Math.abs(a - b) < 1e-5;
}

test("examples", () => {
    assert.ok(isClose(nthPersonGetsNthSeat(1), 1));
    assert.ok(isClose(nthPersonGetsNthSeat(2), 0.5));
});

test("edges", () => {
    assert.ok(isClose(nthPersonGetsNthSeat(3), 0.5));
    assert.ok(isClose(nthPersonGetsNthSeat(100000), 0.5));
});

test("more edges", () => {
    assert.ok(isClose(nthPersonGetsNthSeat(10), 0.5));
    assert.ok(isClose(nthPersonGetsNthSeat(99999), 0.5));
});
