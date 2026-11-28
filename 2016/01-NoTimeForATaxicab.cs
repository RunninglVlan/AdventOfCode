#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2016/day/1
Test.Run((notes, part, expected) => {
    Assert.ActualEqualsExpected(0, expected);
});
