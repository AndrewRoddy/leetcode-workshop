import assert from "node:assert/strict";
import { test } from "node:test";
import { canReach } from "./main.ts";

test("examples", () => {
    assert.equal(canReach([4, 2, 3, 0, 3, 1, 2], 5), true);
    assert.equal(canReach([4, 2, 3, 0, 3, 1, 2], 0), true);
    assert.equal(canReach([3, 0, 2, 1, 2], 2), false);
});

test("edges", () => {
    assert.equal(canReach([0], 0), true);
    assert.equal(canReach([1, 1, 1, 1], 0), false); // No zeros
    assert.equal(canReach([2, 1, 1, 0], 0), true);
});

test("more edges", () => {
    assert.equal(canReach([0, 1], 1), true);
    assert.equal(canReach([1, 0, 1], 2), true); // Has to go left
    assert.equal(canReach([2, 3, 1, 1, 0], 0), true);
    assert.equal(canReach([3, 3, 3, 3, 0, 3], 0), false);
});

test("big", () => {
    // A long walk to the 0 at the end
    const arr = Array.from({ length: 1000 }, (_, i) => i === 999 ? 0 : 1);
    assert.equal(canReach(arr, 0), true);
});

test("big no way", () => {
    // Steps of 2 never land on the last spot
    const arr = Array.from({ length: 1000 }, (_, i) => i === 999 ? 0 : 2);
    assert.equal(canReach(arr, 0), false);
});
