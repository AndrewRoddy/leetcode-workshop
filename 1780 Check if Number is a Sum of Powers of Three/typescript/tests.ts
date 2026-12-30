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
