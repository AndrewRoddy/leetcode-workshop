import assert from "node:assert/strict";
import { test } from "node:test";
import { generateParenthesis } from "./main.ts";

// The answer can be in any order, so sort before comparing
function sorted<T>(items: T[]): T[] {
    return [...items].sort();
}

test("examples", () => {
    assert.deepEqual(sorted(generateParenthesis(3)), sorted(["((()))", "(()())", "(())()", "()(())", "()()()"]));
    assert.deepEqual(sorted(generateParenthesis(1)), sorted(["()"]));
});

test("two pairs", () => {
    assert.deepEqual(sorted(generateParenthesis(2)), sorted(["(())", "()()"]));
});

test("four pairs", () => {
    assert.deepEqual(sorted(generateParenthesis(4)), sorted(["(((())))", "((()()))", "((())())", "((()))()", "(()(()))", "(()()())", "(()())()", "(())(())", "(())()()", "()((()))", "()(()())", "()(())()", "()()(())", "()()()()"]));
});

test("more edges", () => {
    assert.deepEqual(sorted(generateParenthesis(5)), sorted(["((((()))))", "(((()())))", "(((())()))", "(((()))())", "(((())))()", "((()(())))", "((()()()))", "((()())())", "((()()))()", "((())(()))", "((())()())", "((())())()", "((()))(())", "((()))()()", "(()((())))", "(()(()()))", "(()(())())", "(()(()))()", "(()()(()))", "(()()()())", "(()()())()", "(()())(())", "(()())()()", "(())((()))", "(())(()())", "(())(())()", "(())()(())", "(())()()()", "()(((())))", "()((()()))", "()((())())", "()((()))()", "()(()(()))", "()(()()())", "()(()())()", "()(())(())", "()(())()()", "()()((()))", "()()(()())", "()()(())()", "()()()(())", "()()()()()"]));
});
