#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2026/day/8
Test.Run((input, part, expected) => {
    var password = Password.Parse(input);
    var current = password.Seed.ToList();
    for (var i = 0; current.Count < password.Start + password.Length; i++) {
        int length = i + 1;
        for (int j = i + length - 1; j >= i; j--) {
            current.Add(current[j]);
        }
    }
    var finalPassword = current[(password.Start - 1)..(password.Start + password.Length - 1)];
    Assert.ActualEqualsExpected(string.Join("", finalPassword), expected);
});

readonly record struct Password(string Seed, int Start, int Length) {
    public static Password Parse(string input) {
        string[] data = input.Split(Environment.NewLine);
        string seed = data[0].Split(' ').Last();
        string start = data[1].Split(' ').Last();
        string length = data[2].Split(' ').Last();
        return new Password(seed, int.Parse(start), int.Parse(length));
    }
}
