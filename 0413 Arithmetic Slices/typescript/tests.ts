import assert from "node:assert/strict";
import { test } from "node:test";
import { numberOfArithmeticSlices } from "./main.ts";

test("examples", () => {
    assert.equal(numberOfArithmeticSlices([1, 2, 3, 4]), 3);
    assert.equal(numberOfArithmeticSlices([1]), 0);
});

test("edges", () => {
    assert.equal(numberOfArithmeticSlices([1, 2]), 0);
    assert.equal(numberOfArithmeticSlices([7, 7, 7, 7]), 3); // A difference of 0
    assert.equal(numberOfArithmeticSlices([1, 2, 3, 8, 9, 10]), 2); // Two separate sections
    assert.equal(numberOfArithmeticSlices([9, 6, 3, 0, -3]), 6);
    assert.equal(numberOfArithmeticSlices([1, 2, 4, 8]), 0);
});
