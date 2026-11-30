#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2019/day/1
Test.Run((input, part, expected) => {
    var masses = input.Split(Environment.NewLine).Select(int.Parse);
    int fuel = masses.Select(it => it / 3 - 2).Sum();
    Assert.ActualEqualsExpected(fuel, expected);
});
