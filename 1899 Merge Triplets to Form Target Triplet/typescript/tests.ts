import assert from "node:assert/strict";
import { test } from "node:test";
import { mergeTriplets } from "./main.ts";

test("examples", () => {
    assert.equal(mergeTriplets([[2, 5, 3], [1, 8, 4], [1, 7, 5]], [2, 7, 5]), true);
    assert.equal(mergeTriplets([[3, 4, 5], [4, 5, 6]], [3, 2, 5]), false);
    assert.equal(mergeTriplets([[2, 5, 3], [2, 3, 4], [1, 2, 5], [5, 2, 3]], [5, 5, 5]), true);
});

test("edges", () => {
    assert.equal(mergeTriplets([[1, 2, 3]], [1, 2, 3]), true); // Already there
    assert.equal(mergeTriplets([[1, 2, 3]], [3, 2, 1]), false);
    assert.equal(mergeTriplets([[5, 1, 9], [1, 5, 1], [1, 1, 5]], [5, 5, 5]), false); // The only 5 in front comes with a 9
});
