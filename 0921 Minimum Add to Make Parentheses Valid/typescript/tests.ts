import assert from "node:assert/strict";
import { test } from "node:test";
import { minAddToMakeValid } from "./main.ts";

test("examples", () => {
    assert.equal(minAddToMakeValid("())"), 1);
    assert.equal(minAddToMakeValid("((("), 3);
});

test("edges", () => {
    assert.equal(minAddToMakeValid("()"), 0);
    assert.equal(minAddToMakeValid(")("), 2); // Even, but in the wrong order
    assert.equal(minAddToMakeValid("()))(("), 4);
});
