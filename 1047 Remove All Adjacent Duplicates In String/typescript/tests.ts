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
