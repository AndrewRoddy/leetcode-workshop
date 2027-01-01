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

test("more edges", () => {
    assert.equal(isPalindrome(1001), true); // Zeros in the middle
    assert.equal(isPalindrome(1000021), false);
    assert.equal(isPalindrome(1000030001), false);
    assert.equal(isPalindrome(2147447412), true); // The biggest palindrome that fits in 32 bits
    assert.equal(isPalindrome(1234567899), false); // Doesn't fit in 32 bits once reversed
});
