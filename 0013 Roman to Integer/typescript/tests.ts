import assert from "node:assert/strict";
import { test } from "node:test";
import { romanToInt } from "./main.ts";

// Builds the numeral for a number, so every answer can be checked
function toRoman(num: number): string {
    const symbols: [number, string][] = [
        [1000, "M"], [900, "CM"], [500, "D"], [400, "CD"],
        [100, "C"], [90, "XC"], [50, "L"], [40, "XL"],
        [10, "X"], [9, "IX"], [5, "V"], [4, "IV"], [1, "I"],
    ];
    let result = "";
    for (const [value, symbol] of symbols) {
        while (num >= value) {
            result += symbol;
            num -= value;
        }
    }
    return result;
}

test("examples", () => {
    assert.equal(romanToInt("III"), 3);
    assert.equal(romanToInt("V"), 5);
    assert.equal(romanToInt("LVIII"), 58);
    assert.equal(romanToInt("MCMXCIV"), 1994);
});

test("every numeral", () => {
    // 1 to 3999 is every input LeetCode allows
    for (let num = 1; num <= 3999; num++) {
        const numeral = toRoman(num);
        const result = romanToInt(numeral);
        assert.equal(result, num, `${numeral} should be ${num}, got ${result}`);
    }
});
