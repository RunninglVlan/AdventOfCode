#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include IntcodeComputer.cs

// https://adventofcode.com/2019/day/5
var consoleOut = Console.Out;
var computer = new IntcodeComputer();
Test.Run((program, part, expected) => {
    int input = part == 1 ? 1 : 5;
    SimulateInputOutput(input, out var stringOut);
    computer.Run(program);
    string output = Output(stringOut);
    Assert.ActualEqualsExpected(output, expected);
});
return;

void SimulateInputOutput(int input, out StringWriter stringWriter) {
    Console.SetIn(new StringReader(input.ToString()));
    Console.SetOut(stringWriter = new StringWriter());
}

string Output(StringWriter stringWriter) {
    string result = stringWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Last();
    Console.SetOut(consoleOut);
    return result;
}
