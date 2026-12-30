import assert from "node:assert/strict";
import { test } from "node:test";
import { BrowserHistory } from "./main.ts";

test("examples", () => {
    const history = new BrowserHistory("leetcode.com");
    history.visit("google.com");
    history.visit("facebook.com");
    history.visit("youtube.com");
    assert.equal(history.back(1), "facebook.com");
    assert.equal(history.back(1), "google.com");
    assert.equal(history.forward(1), "facebook.com");
    history.visit("linkedin.com");
    assert.equal(history.forward(2), "linkedin.com");
    assert.equal(history.back(2), "google.com");
    assert.equal(history.back(7), "leetcode.com");
});

test("never leaves home", () => {
    const history = new BrowserHistory("a.com");
    assert.equal(history.back(5), "a.com");
    assert.equal(history.forward(5), "a.com");
});

test("visit after going back", () => {
    const history = new BrowserHistory("a.com");
    history.visit("b.com");
    history.visit("c.com");
    assert.equal(history.back(2), "a.com");
    history.visit("d.com");
    assert.equal(history.forward(1), "d.com");
    assert.equal(history.back(1), "a.com");
    assert.equal(history.forward(9), "d.com"); // b.com and c.com are gone
});
