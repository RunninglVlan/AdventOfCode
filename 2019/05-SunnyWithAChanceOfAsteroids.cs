#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include IntcodeComputer.cs

// https://adventofcode.com/2019/day/5
Test.Run((program, part, expected) => {
    int input = part == 1 ? 1 : 5;
    Console.SetIn(new StringReader(input.ToString()));
    var consoleOut = Console.Out;
    var stringOut = new StringWriter();
    Console.SetOut(stringOut);
    var computer = new IntcodeComputer();
    computer.Run(program);
    string output = stringOut.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Last();
    Console.SetOut(consoleOut);
    Assert.ActualEqualsExpected(output, expected);
});
