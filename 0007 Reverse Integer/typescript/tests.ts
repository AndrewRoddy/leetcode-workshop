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

test("more edges", () => {
    assert.equal(reverse(-10), -1);
    assert.equal(reverse(1000000003), 0); // 3000000001 is too big
    assert.equal(reverse(1463847412), 2147483641); // Just fits
    assert.equal(reverse(-1463847412), -2147483641);
    assert.equal(reverse(-1563847412), 0);
    assert.equal(reverse(900000), 9);
});
