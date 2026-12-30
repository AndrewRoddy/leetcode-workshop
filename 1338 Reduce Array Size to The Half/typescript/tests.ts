import assert from "node:assert/strict";
import { test } from "node:test";
import { minSetSize } from "./main.ts";

test("examples", () => {
    assert.equal(minSetSize([3, 3, 3, 3, 5, 5, 5, 2, 2, 7]), 2);
    assert.equal(minSetSize([7, 7, 7, 7, 7, 7]), 1);
});

test("edges", () => {
    assert.equal(minSetSize([1, 9]), 1);
    assert.equal(minSetSize([1, 2, 3, 4, 5, 6]), 3); // All different
    assert.equal(minSetSize([1, 1, 2, 3]), 1); // Exactly half
});
