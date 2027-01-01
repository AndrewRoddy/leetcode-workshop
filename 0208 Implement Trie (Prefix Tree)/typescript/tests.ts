import assert from "node:assert/strict";
import { test } from "node:test";
import { Trie } from "./main.ts";

test("examples", () => {
    const trie = new Trie();
    trie.insert("apple");
    assert.equal(trie.search("apple"), true);
    assert.equal(trie.search("app"), false);
    assert.equal(trie.startsWith("app"), true);
    trie.insert("app");
    assert.equal(trie.search("app"), true);
});

test("empty trie", () => {
    const trie = new Trie();
    assert.equal(trie.search("a"), false);
    assert.equal(trie.startsWith("a"), false);
});

test("shared letters", () => {
    const trie = new Trie();
    trie.insert("car");
    trie.insert("cat");
    trie.insert("dog");
    assert.equal(trie.search("cat"), true);
    assert.equal(trie.search("cats"), false);
    assert.equal(trie.startsWith("ca"), true);
    assert.equal(trie.startsWith("cart"), false);
    assert.equal(trie.startsWith("dog"), true); // A whole word counts
});

test("middle of a word", () => {
    const trie = new Trie();
    trie.insert("apple");
    assert.equal(trie.startsWith("pple"), false); // Has to be the start
    assert.equal(trie.search("pple"), false);
    assert.equal(trie.startsWith("apple"), true);
    assert.equal(trie.startsWith("apples"), false);
    trie.insert("apple");
    assert.equal(trie.search("apple"), true);
});

test("longest word", () => {
    // 2000 letters, the most LeetCode allows
    const trie = new Trie();
    trie.insert("a".repeat(2000));
    assert.equal(trie.search("a".repeat(2000)), true);
    assert.equal(trie.search("a".repeat(1999)), false);
    assert.equal(trie.startsWith("a".repeat(1999)), true);
    assert.equal(trie.startsWith("a".repeat(1999) + "b"), false);
});
