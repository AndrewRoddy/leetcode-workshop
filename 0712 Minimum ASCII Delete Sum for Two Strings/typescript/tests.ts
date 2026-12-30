import assert from "node:assert/strict";
import { test } from "node:test";
import { minimumDeleteSum } from "./main.ts";

test("examples", () => {
    assert.equal(minimumDeleteSum("sea", "eat"), 231);
    assert.equal(minimumDeleteSum("delete", "leet"), 403);
});

test("edges", () => {
    assert.equal(minimumDeleteSum("abc", "abc"), 0);
    assert.equal(minimumDeleteSum("a", "b"), 195); // Nothing in common
    assert.equal(minimumDeleteSum("ab", "ba"), 194); // Keep the b, it costs more
});
