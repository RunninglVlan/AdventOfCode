#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2017/day/2
Test.Run((notes, part, expected) => {
    int[][] rows = [.. notes.Split(Environment.NewLine).Select(it => it.Split("\t").Select(int.Parse).ToArray())];
    int checksum = rows.Sum(it => it.Max() - it.Min());
    Assert.ActualEqualsExpected(checksum, expected);
});
