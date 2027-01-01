import assert from "node:assert/strict";
import { test } from "node:test";
import { letterCasePermutation } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(letterCasePermutation("a1b2")), sorted(["a1b2", "a1B2", "A1b2", "A1B2"]));
    assert.deepEqual(sorted(letterCasePermutation("3z4")), sorted(["3z4", "3Z4"]));
});

test("edges", () => {
    assert.deepEqual(sorted(letterCasePermutation("12345")), sorted(["12345"])); // No letters
    assert.deepEqual(sorted(letterCasePermutation("C")), sorted(["c", "C"]));
    assert.deepEqual(sorted(letterCasePermutation("Ab")), sorted(["ab", "aB", "Ab", "AB"]));
});

test("more edges", () => {
    assert.deepEqual(sorted(letterCasePermutation("Z9z")), sorted(["Z9Z", "Z9z", "z9Z", "z9z"]));
    assert.deepEqual(sorted(letterCasePermutation("abc")), sorted(["ABC", "ABc", "AbC", "Abc", "aBC", "aBc", "abC", "abc"]));
    assert.deepEqual(sorted(letterCasePermutation("0")), sorted(["0"]));
});
