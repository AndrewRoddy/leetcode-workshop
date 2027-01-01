import assert from "node:assert/strict";
import { test } from "node:test";
import { checkPowersOfThree } from "./main.ts";

test("examples", () => {
    assert.equal(checkPowersOfThree(12), true);
    assert.equal(checkPowersOfThree(91), true);
    assert.equal(checkPowersOfThree(21), false);
});

test("edges", () => {
    assert.equal(checkPowersOfThree(1), true);
    assert.equal(checkPowersOfThree(2), false); // Would need 1 twice
    assert.equal(checkPowersOfThree(6), false);
    assert.equal(checkPowersOfThree(4782969), true); // 3^14
    assert.equal(checkPowersOfThree(10000000), false);
});

test("more edges", () => {
    assert.equal(checkPowersOfThree(3), true);
    assert.equal(checkPowersOfThree(4), true); // 1 + 3
    assert.equal(checkPowersOfThree(5), false);
    assert.equal(checkPowersOfThree(4782970), true); // 3^14 + 1
    assert.equal(checkPowersOfThree(4782971), false); // 3^14 + 1 + 1
    assert.equal(checkPowersOfThree(7174453), true); // Every power from 1 to 3^14
    assert.equal(checkPowersOfThree(9565938), false); // 3^14 twice
});
