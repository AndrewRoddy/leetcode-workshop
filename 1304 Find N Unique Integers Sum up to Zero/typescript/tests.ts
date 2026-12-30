import assert from "node:assert/strict";
import { test } from "node:test";
import { sumZero } from "./main.ts";

test("every n", () => {
    // Any answer works as long as it is n unique integers that sum to zero
    // 1 to 1000 is every input LeetCode allows
    for (let n = 1; n <= 1000; n++) {
        const result = sumZero(n);
        assert.equal(result.length, n, `Wrong length for n = ${n}`);
        assert.equal(new Set(result).size, n, `Repeated number for n = ${n}`);
        assert.ok(result.every(Number.isInteger), `Not all integers for n = ${n}`);
        assert.equal(result.reduce((total, num) => total + num, 0), 0, `Wrong sum for n = ${n}`);
    }
});
