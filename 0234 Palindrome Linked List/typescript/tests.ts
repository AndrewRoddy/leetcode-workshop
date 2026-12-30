import assert from "node:assert/strict";
import { test } from "node:test";
import { makeList } from "./linked-list.ts";
import { isPalindrome } from "./main.ts";

test("examples", () => {
    assert.equal(isPalindrome(makeList([1, 2, 2, 1])), true);
    assert.equal(isPalindrome(makeList([1, 2])), false);
});

test("edges", () => {
    assert.equal(isPalindrome(makeList([1])), true);
    assert.equal(isPalindrome(makeList([1, 2, 1])), true);
    assert.equal(isPalindrome(makeList([1, 2, 3, 1])), false);
    assert.equal(isPalindrome(makeList([1, 1, 2, 1])), false);
});
