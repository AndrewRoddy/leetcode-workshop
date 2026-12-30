import assert from "node:assert/strict";
import { test } from "node:test";
import { isPalindrome } from "./main.ts";

test("examples", () => {
    assert.equal(isPalindrome(121), true);
    assert.equal(isPalindrome(-121), false);
    assert.equal(isPalindrome(10), false);
});

test("edges", () => {
    assert.equal(isPalindrome(0), true);
    assert.equal(isPalindrome(7), true);
    assert.equal(isPalindrome(1221), true);
    assert.equal(isPalindrome(1231), false);
    assert.equal(isPalindrome(2 ** 31 - 1), false);
});
