#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2018/day/1
Test.Run((notes, part, expected) => {
    int[] frequencyChanges = [.. notes.Split(Environment.NewLine).Select(int.Parse)];
    var current = 0;
    foreach (int change in frequencyChanges) {
        current += change;
    }
    Assert.ActualEqualsExpected(current, expected);
});
