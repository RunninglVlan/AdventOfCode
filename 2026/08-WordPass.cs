#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/StringExtensions.cs

// https://adventofcode.com/2026/day/8
Test.Run((input, part, expected) => {
    long offset = part == 1 ? 0 : 100_000_000_000_000;
    var password = Password.Parse(input, offset);
    var current = password.Seed.ToList();
    if (part == 1) {
        for (var leftStart = 0; current.Count < password.End; leftStart++) {
            int leftEnd = leftStart * 2 + 1;
            var left = current[leftStart..leftEnd];
            left.Reverse();
            current.AddRange(left);
        }
        var start = (int)password.Start;
        var end = (int)password.End;
        var finalPassword = current[start..end];
        Assert.ActualEqualsExpected(string.Concat(finalPassword), expected);
    } else {
        long currentCount = current.Count;
        int leftStart = 0;
        long rightOffset;
        for (;; leftStart++) {
            rightOffset = currentCount;
            currentCount += leftStart + 1;
            if (password.Start < currentCount) {
                break;
            }
        }
        int leftEnd = leftStart * 2 + 1;
        for (var i = 0; current.Count < leftEnd; i++) {
            int lol = i * 2 + 1;
            var left = current[i..lol];
            left.Reverse();
            current.AddRange(left);
        }
        var right = current[leftStart..leftEnd];
        right.Reverse();
        var start = (int)(password.Start - rightOffset);
        var end = (int)(password.End - rightOffset);
        var finalPassword = right[start..end];
        Assert.ActualEqualsExpected(string.Concat(finalPassword), expected);
    }
});

readonly record struct Password(string Seed, long Start, long End) {
    public static Password Parse(string input, long offset) {
        string[] data = input.Split(Environment.NewLine);
        string seed = data[0].Split(' ').Last();
        long start = data[1].Split(' ').Last().ToInt() - 1 + offset;
        long length = data[2].Split(' ').Last().ToInt();
        return new Password(seed, start, start + length);
    }
}
