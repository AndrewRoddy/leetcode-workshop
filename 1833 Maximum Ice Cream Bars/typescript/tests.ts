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
