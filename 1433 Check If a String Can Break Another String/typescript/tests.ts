import assert from "node:assert/strict";
import { test } from "node:test";
import { checkIfCanBreak } from "./main.ts";

test("examples", () => {
    assert.equal(checkIfCanBreak("abc", "xya"), true);
    assert.equal(checkIfCanBreak("abe", "acd"), false);
    assert.equal(checkIfCanBreak("leetcodee", "interview"), true);
});

test("edges", () => {
    assert.equal(checkIfCanBreak("a", "a"), true);
    assert.equal(checkIfCanBreak("z", "a"), true); // s1 breaks s2
    assert.equal(checkIfCanBreak("az", "bb"), false);
});
