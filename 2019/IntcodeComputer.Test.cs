#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include IntcodeComputer.cs

Test.CaseFile = "IntcodeComputer.Test.cases";
var computer = new IntcodeComputer();
Test.Run((program, _, expected) => {
    int result = computer.Run(program);
    Assert.ActualEqualsExpected(result, expected);
});
