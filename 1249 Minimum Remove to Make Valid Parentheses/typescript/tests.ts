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
