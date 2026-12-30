import assert from "node:assert/strict";
import { test } from "node:test";
import { getNoZeroIntegers } from "./main.ts";

test("every n", () => {
    // Any answer works as long as both are positive integers, have no zeros, and sum to n
    // 2 to 10000 is every input LeetCode allows
    for (let n = 2; n <= 10000; n++) {
        const result = getNoZeroIntegers(n);
        assert.equal(result.length, 2, `Wrong length for n = ${n}`);
        assert.ok(result.every((num) => Number.isInteger(num) && num > 0), `Not positive integers for n = ${n}`);
        assert.ok(!result.join("").includes("0"), `Has a zero for n = ${n}`);
        assert.equal(result[0] + result[1], n, `Wrong sum for n = ${n}`);
    }
});
