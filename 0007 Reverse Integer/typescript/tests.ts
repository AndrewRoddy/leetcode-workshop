import assert from "node:assert/strict";
import { test } from "node:test";
import { reverse } from "./main.ts";

test("examples", () => {
    assert.equal(reverse(123), 321);
    assert.equal(reverse(-123), -321);
    assert.equal(reverse(120), 21);
});

test("edges", () => {
    assert.equal(reverse(0), 0);
    assert.equal(reverse(-2147483412), -2143847412);
});

test("too big", () => {
    // Doesn't fit in 32 bits once reversed. Numbers here can go higher, so this needs its own check
    assert.equal(reverse(1534236469), 0);
    assert.equal(reverse(2 ** 31 - 1), 0);
    assert.equal(reverse(-(2 ** 31)), 0);
});
