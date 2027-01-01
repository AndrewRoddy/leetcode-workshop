import assert from "node:assert/strict";
import { test } from "node:test";
import { fractionAddition } from "./main.ts";

test("examples", () => {
    assert.equal(fractionAddition("-1/2+1/2"), "0/1");
    assert.equal(fractionAddition("-1/2+1/2+1/3"), "1/3");
    assert.equal(fractionAddition("1/3-1/2"), "-1/6");
});

test("edges", () => {
    assert.equal(fractionAddition("5/3+1/3"), "2/1"); // A whole number
    assert.equal(fractionAddition("7/10"), "7/10");
    assert.equal(fractionAddition("-1/10-9/10"), "-1/1"); // Two digits
    assert.equal(fractionAddition("1/2+1/3+1/4"), "13/12");
});

test("more edges", () => {
    assert.equal(fractionAddition("1/2-1/6"), "1/3"); // Simplified
    assert.equal(fractionAddition("-5/2+10/3+7/9"), "29/18");
    assert.equal(fractionAddition("-1/3-1/3-1/3"), "-1/1");
    assert.equal(fractionAddition("10/1-1/10"), "99/10");
    assert.equal(fractionAddition("1/2+1/3+1/4+1/5+1/6+1/7+1/8+1/9+1/10+1/1"), "7381/2520"); // Ten fractions, the most LeetCode allows
});
