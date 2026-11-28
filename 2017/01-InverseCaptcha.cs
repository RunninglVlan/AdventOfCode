#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2017/day/1
Test.Run((notes, part, expected) => {
    var sum = 0;
    int[] digits = [.. notes.Select(it => (int)char.GetNumericValue(it))];
    int increment = part == 1 ? 1 : digits.Length / 2;
    for (var i = 0; i < digits.Length; i++) {
        int current = digits[i];
        int next = digits[(i + increment) % digits.Length];
        if (current == next) {
            sum += current;
        }
    }
    Assert.ActualEqualsExpected(sum, expected);
});
