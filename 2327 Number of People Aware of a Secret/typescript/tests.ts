import assert from "node:assert/strict";
import { test } from "node:test";
import { peopleAwareOfSecret } from "./main.ts";

test("examples", () => {
    assert.equal(peopleAwareOfSecret(6, 2, 4), 5);
    assert.equal(peopleAwareOfSecret(4, 1, 3), 6);
});

test("share once", () => {
    // Everyone shares once then forgets, so only the newest two people know
    assert.equal(peopleAwareOfSecret(5, 1, 2), 2);
});

test("nobody forgets", () => {
    // Nobody forgets in time, so it doubles every day: 2^(n-1) % (10^9 + 7)
    let expected = 1;
    for (let day = 2; day <= 1000; day++) expected = (expected * 2) % 1_000_000_007;
    assert.equal(peopleAwareOfSecret(1000, 1, 1000), expected);
});

test("more edges", () => {
    assert.equal(peopleAwareOfSecret(2, 1, 2), 2);
    assert.equal(peopleAwareOfSecret(10, 3, 5), 5);
    assert.equal(peopleAwareOfSecret(1000, 500, 1000), 501);
    assert.equal(peopleAwareOfSecret(1000, 1, 2), 2);
});
