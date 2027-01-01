import assert from "node:assert/strict";
import { test } from "node:test";
import { numTilePossibilities } from "./main.ts";

test("examples", () => {
    assert.equal(numTilePossibilities("AAB"), 8);
    assert.equal(numTilePossibilities("AAABBC"), 188);
    assert.equal(numTilePossibilities("V"), 1);
});

test("edges", () => {
    assert.equal(numTilePossibilities("AA"), 2);
    assert.equal(numTilePossibilities("AB"), 4);
    assert.equal(numTilePossibilities("AAAAAAA"), 7);
    assert.equal(numTilePossibilities("ABCDEFG"), 13699); // All different
});

test("more edges", () => {
    assert.equal(numTilePossibilities("AABB"), 18);
    assert.equal(numTilePossibilities("ABC"), 15);
    assert.equal(numTilePossibilities("AAABBBC"), 447);
});
