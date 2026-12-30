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
