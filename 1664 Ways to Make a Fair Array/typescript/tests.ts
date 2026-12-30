import assert from "node:assert/strict";
import { test } from "node:test";
import { waysToMakeFair } from "./main.ts";

test("examples", () => {
    assert.equal(waysToMakeFair([2, 1, 6, 4]), 1);
    assert.equal(waysToMakeFair([1, 1, 1]), 3);
    assert.equal(waysToMakeFair([1, 2, 3]), 0);
});

test("edges", () => {
    assert.equal(waysToMakeFair([5]), 1); // An empty array is fair
    assert.equal(waysToMakeFair([3, 4]), 0);
    assert.equal(waysToMakeFair([4, 1, 1, 2, 5, 1, 5, 4]), 2);
});
