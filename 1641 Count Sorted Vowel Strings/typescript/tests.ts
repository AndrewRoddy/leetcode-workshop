import assert from "node:assert/strict";
import { test } from "node:test";
import { countVowelStrings } from "./main.ts";

test("examples", () => {
    assert.equal(countVowelStrings(1), 5);
    assert.equal(countVowelStrings(2), 15);
    assert.equal(countVowelStrings(33), 66045);
});

test("edges", () => {
    assert.equal(countVowelStrings(3), 35);
    assert.equal(countVowelStrings(50), 316251); // The largest n
});

test("more edges", () => {
    assert.equal(countVowelStrings(4), 70);
    assert.equal(countVowelStrings(10), 1001);
    assert.equal(countVowelStrings(49), 292825);
});
