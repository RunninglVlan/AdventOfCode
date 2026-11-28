#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2015/day/3
Test.Run((notes, part, expected) => {
    int result = 0;
    Assert.ActualEqualsExpected(result, expected);
});
