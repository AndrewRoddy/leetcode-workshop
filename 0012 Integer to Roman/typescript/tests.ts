import assert from "node:assert/strict";
import { test } from "node:test";
import { intToRoman } from "./main.ts";

test("examples", () => {
    assert.equal(intToRoman(3749), "MMMDCCXLIX");
    assert.equal(intToRoman(58), "LVIII");
    assert.equal(intToRoman(1994), "MCMXCIV");
});

test("edges", () => {
    assert.equal(intToRoman(1), "I");
    assert.equal(intToRoman(4), "IV");
    assert.equal(intToRoman(10), "X");
    assert.equal(intToRoman(444), "CDXLIV");
    assert.equal(intToRoman(3000), "MMM");
    assert.equal(intToRoman(3888), "MMMDCCCLXXXVIII"); // The longest one
    assert.equal(intToRoman(3999), "MMMCMXCIX");
});
