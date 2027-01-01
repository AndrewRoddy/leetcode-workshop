import assert from "node:assert/strict";
import { test } from "node:test";
import { numUniqueEmails } from "./main.ts";

test("examples", () => {
    assert.equal(numUniqueEmails(["test.email+alex@leetcode.com", "test.e.mail+bob.cathy@leetcode.com", "testemail+david@lee.tcode.com"]), 2);
    assert.equal(numUniqueEmails(["a@leetcode.com", "b@leetcode.com", "c@leetcode.com"]), 3);
});

test("edges", () => {
    assert.equal(numUniqueEmails(["a@x.com"]), 1);
    assert.equal(numUniqueEmails(["a.b@x.com", "ab@x.com", "a.b+c@x.com"]), 1);
    assert.equal(numUniqueEmails(["ab@x.y.com", "ab@xy.com"]), 2); // Dots matter in the domain
    assert.equal(numUniqueEmails(["a+b+c@x.com", "a+d@x.com"]), 1);
});

test("more edges", () => {
    assert.equal(numUniqueEmails(["a.b.c@x.com", "abc@x.com"]), 1); // More than one dot
    assert.equal(numUniqueEmails(["ab@c.com", "a@bc.com"]), 2); // The @ is in a different place
    assert.equal(numUniqueEmails(["a+b.c@x.com", "a+@x.com", "a@x.com"]), 1);
});
