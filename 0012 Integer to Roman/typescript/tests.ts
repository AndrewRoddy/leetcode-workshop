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

test("more edges", () => {
    assert.equal(intToRoman(9), "IX");
    assert.equal(intToRoman(40), "XL");
    assert.equal(intToRoman(90), "XC");
    assert.equal(intToRoman(400), "CD");
    assert.equal(intToRoman(900), "CM");
    assert.equal(intToRoman(500), "D");
    assert.equal(intToRoman(2025), "MMXXV");
    assert.equal(intToRoman(1666), "MDCLXVI"); // One of each
});
