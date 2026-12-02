#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include IntcodeComputer.cs

Test.CaseFile = "IntcodeComputerTest.cases";
var computer = new IntcodeComputer();
Test.Run((program, part, expected) => {
    var consoleOut = Console.Out;
    StringWriter? stringOut = null;
    if (part % 10 > 0) {
        int input = part / 10;
        Console.SetIn(new StringReader(input.ToString()));
        stringOut = new StringWriter();
        Console.SetOut(stringOut);
    }
    if (stringOut == null) {
        int result = computer.Run(program);
        Assert.ActualEqualsExpected(result, expected);
    } else {
        computer.Run(program);
        Console.SetOut(consoleOut);
        string output = stringOut.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Last();
        Assert.ActualEqualsExpected(output, expected);
    }
});
