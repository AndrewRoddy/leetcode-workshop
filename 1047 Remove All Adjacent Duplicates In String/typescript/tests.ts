import assert from "node:assert/strict";
import { test } from "node:test";
import { removeDuplicates } from "./main.ts";

test("examples", () => {
    assert.equal(removeDuplicates("abbaca"), "ca");
    assert.equal(removeDuplicates("azxxzy"), "ay");
});

test("edges", () => {
    assert.equal(removeDuplicates("a"), "a");
    assert.equal(removeDuplicates("aa"), "");
    assert.equal(removeDuplicates("aaa"), "a"); // Only two are removed at a time
    assert.equal(removeDuplicates("abccba"), "");
    assert.equal(removeDuplicates("abc"), "abc");
});

test("biggest", () => {
    // About 100,000 letters, the most LeetCode allows. Everything between z and y cancels out from the middle
    // Starting over after every removal takes billions of steps
    assert.equal(removeDuplicates("z" + "ab".repeat(24999) + "ba".repeat(24999) + "y"), "zy");
});
