import assert from "node:assert/strict";
import { test } from "node:test";
import { getHappyString } from "./main.ts";

test("examples", () => {
    assert.equal(getHappyString(1, 3), "c");
    assert.equal(getHappyString(1, 4), "");
    assert.equal(getHappyString(3, 9), "cab");
});

test("edges", () => {
    assert.equal(getHappyString(1, 1), "a");
    assert.equal(getHappyString(2, 7), ""); // Just past the last one
    assert.equal(getHappyString(2, 6), "cb"); // The last one
    assert.equal(getHappyString(10, 100), "abacbabacb");
});
