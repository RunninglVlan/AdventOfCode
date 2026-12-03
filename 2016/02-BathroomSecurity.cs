#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2016/day/2
Test.Run((input, part, expected) => {
    string[] directions = input.Split(Environment.NewLine);
    string code = Keypad.Code(directions);
    Assert.ActualEqualsExpected(code, expected);
});

static class Keypad {
    const int MIN = 1, MAX = 9;

    static readonly Dictionary<char, int> SHIFTS = new() {
        { 'U', -3 },
        { 'D', 3 },
        { 'L', -1 },
        { 'R', 1 }
    };

    public static string Code(string[] directions) {
        var current = 5;
        var codeDigits = directions.Select(it => CodeDigit(ref current, it));
        return string.Join("", codeDigits);
    }

    static int CodeDigit(ref int current, string directions) {
        foreach (char direction in directions) {
            int next = current + SHIFTS[direction];
            if (next is >= MIN and <= MAX) {
                current = next;
            }
        }
        return current;
    }
}
