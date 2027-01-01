import assert from "node:assert/strict";
import { test } from "node:test";
import { minRemoveToMakeValid } from "./main.ts";

test("examples", () => {
    assert.ok(["lee(t(c)o)de", "lee(t(c)ode)", "lee(t(co)de)"].includes(minRemoveToMakeValid("lee(t(c)o)de)")));
    assert.ok(["ab(c)d"].includes(minRemoveToMakeValid("a)b(c)d")));
    assert.ok([""].includes(minRemoveToMakeValid("))((")));
});

test("edges", () => {
    assert.ok(["abc"].includes(minRemoveToMakeValid("abc")));
    assert.ok(["(a(bc)d)", "(ab(c)d)", "a(b(c)d)"].includes(minRemoveToMakeValid("(a(b(c)d)")));
    assert.ok(["a"].includes(minRemoveToMakeValid(")a(")));
});

test("more edges", () => {
    assert.ok(["()()"].includes(minRemoveToMakeValid("())()(((")));
    assert.ok([""].includes(minRemoveToMakeValid("(")));
    assert.ok(["a(b)c"].includes(minRemoveToMakeValid("a(b)c"))); // Nothing to remove
    assert.ok(["(a)"].includes(minRemoveToMakeValid("((a)")));
});

test("biggest", () => {
    // 100,000 brackets, the most LeetCode allows. None of them match
    const s = ")".repeat(50000) + "(".repeat(50000);
    assert.ok([""].includes(minRemoveToMakeValid(s)));
});

test("biggest mixed", () => {
    // Only the letter in the middle is left
    const s = ")".repeat(50000) + "x" + "(".repeat(49999);
    assert.ok(["x"].includes(minRemoveToMakeValid(s)));
});
