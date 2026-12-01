#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2026/day/1
Test.Run((input, part, expected) => {
    int[] ids = [.. input.Split(Environment.NewLine).Select(int.Parse)];
    Dictionary<int, int> frequencies = [];
    foreach (int id in ids) {
        int count = frequencies.GetValueOrDefault(id, 0);
        frequencies[id] = count + 1;
    }
    var result = 1;
    var sorted = part == 1
            ? frequencies.OrderByDescending(it => it.Value)
            : frequencies.OrderBy(it => it.Value);
    foreach ((int id, int _) in sorted.Take(3)) {
        result *= id;
    }
    Assert.ActualEqualsExpected(result, expected);
});
