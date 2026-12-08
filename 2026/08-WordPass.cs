#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/StringExtensions.cs

// https://adventofcode.com/2026/day/8
Test.Run((input, part, expected) => {
    var password = Password.Parse(input);
    var current = password.Seed.ToList();
    for (var i = 0; current.Count < password.End; i++) {
        int length = i + 1;
        for (int j = i + length - 1; j >= i; j--) {
            current.Add(current[j]);
        }
    }
    var finalPassword = current[password.Start..password.End];
    Assert.ActualEqualsExpected(string.Concat(finalPassword), expected);
});

readonly record struct Password(string Seed, int Start, int End) {
    public static Password Parse(string input) {
        string[] data = input.Split(Environment.NewLine);
        string seed = data[0].Split(' ').Last();
        int start = data[1].Split(' ').Last().ToInt() - 1;
        int length = data[2].Split(' ').Last().ToInt();
        return new Password(seed, start, start + length);
    }
}
