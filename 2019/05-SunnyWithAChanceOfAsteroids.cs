#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include IntcodeComputer.cs

// https://adventofcode.com/2019/day/5
Test.Run((program, part, expected) => {
    const string input = "1";
    Console.SetIn(new StringReader(input));
    var consoleOut = Console.Out;
    var stringOut = new StringWriter();
    Console.SetOut(stringOut);
    var computer = new IntcodeComputer();
    computer.Run(program);
    string output = stringOut.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Last();
    Console.SetOut(consoleOut);
    Assert.ActualEqualsExpected(output, expected);
});
