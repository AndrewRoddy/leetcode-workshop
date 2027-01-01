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

// A different address for every number
function site(i: number): string {
    const letters = "abcdefghijklmnopqrstuvwxyz";
    return letters.charAt(Math.floor(i / 26)) + letters.charAt(i % 26) + ".com";
}

test("many pages", () => {
    // 100 pages after the first, like aa.com and ab.com
    const history = new BrowserHistory("home.com");
    for (let i = 0; i < 100; i++) history.visit(site(i));
    assert.equal(history.back(1), site(98));
    assert.equal(history.back(99), "home.com");
    assert.equal(history.forward(50), site(49));
    history.visit("new.com");
    assert.equal(history.forward(100), "new.com");
    assert.equal(history.back(1), site(49));
    assert.equal(history.back(100), "home.com");
});
