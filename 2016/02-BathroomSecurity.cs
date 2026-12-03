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
    const int WIDTH = 3;

    static readonly Dictionary<char, int> VERTICAL = new() {
        { 'U', -WIDTH },
        { 'D', WIDTH }
    };

    static readonly Dictionary<char, int> HORIZONTAL = new() {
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
            if (VERTICAL.TryGetValue(direction, out int offset)) {
                int next = current + offset;
                if (next is >= MIN and <= MAX) {
                    current = next;
                }
            } else {
                int lol = (current - 1) / WIDTH;
                int min = lol * WIDTH;
                int max = min + WIDTH;
                int next = current + HORIZONTAL[direction];
                if (next > min && next <= max) {
                    current = next;
                }
            }
        }
        return current;
    }
}
