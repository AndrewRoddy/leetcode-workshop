import assert from "node:assert/strict";
import { test } from "node:test";
import { maximumScore } from "./main.ts";

test("examples", () => {
    assert.equal(maximumScore(2, 4, 6), 6);
    assert.equal(maximumScore(4, 4, 6), 7);
    assert.equal(maximumScore(1, 8, 8), 8);
});

test("edges", () => {
    assert.equal(maximumScore(1, 1, 1), 1);
    assert.equal(maximumScore(1, 1, 100), 2); // One huge pile
    assert.equal(maximumScore(100, 1, 1), 2);
    assert.equal(maximumScore(100000, 100000, 100000), 150000);
});

test("more edges", () => {
    assert.equal(maximumScore(3, 5, 9), 8);
    assert.equal(maximumScore(5, 5, 1), 5);
    assert.equal(maximumScore(3, 3, 2), 4);
    assert.equal(maximumScore(100000, 99999, 1), 100000);
});
