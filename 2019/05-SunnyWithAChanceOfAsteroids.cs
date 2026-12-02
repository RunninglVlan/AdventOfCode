#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include IntcodeComputer.cs

// https://adventofcode.com/2019/day/5
Test.Run((program, part, expected) => {
    var computer = new IntcodeComputer();
    computer.Run(program);
    // Assert.ActualEqualsExpected(0, expected);
});
