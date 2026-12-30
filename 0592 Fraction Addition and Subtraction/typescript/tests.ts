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
