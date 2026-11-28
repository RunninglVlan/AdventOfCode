#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2018/day/1
Test.Run((notes, part, expected) => {
    int[] frequencyChanges = [.. notes.Split(Environment.NewLine).Select(int.Parse)];
    var current = 0;
    HashSet<int> frequencies = [current];
    for (var i = 0;;) {
        int change = frequencyChanges[i];
        current += change;
        if (!frequencies.Add(current)) {
            break;
        }
        if (++i < frequencyChanges.Length) {
            continue;
        }
        if (part == 1) {
            break;
        }
        i = 0;
    }
    Assert.ActualEqualsExpected(current, expected);
});
