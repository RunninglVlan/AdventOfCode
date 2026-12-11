#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/StringExtensions.cs

using System.Diagnostics;

// https://adventofcode.com/2026/day/11
Test.Run((input, part, expected) => {
    long accumulator = 2026;
    foreach (string instruction in input.Split(Environment.NewLine)) {
        accumulator = Execute(instruction, accumulator);
    }
    Assert.ActualEqualsExpected(accumulator, expected);
});
return;

long Execute(string instruction, long accumulator) {
    string[] data = instruction.Split(' ');
    if (data[^4] == "if") {
        long comparison = data[^1].ToLong();
        string operation = data[^2];
        if (operation == "<" && accumulator >= comparison || operation == ">" && accumulator <= comparison) {
            return accumulator;
        }
    }
    if (data[3] == "+") {
        return accumulator + data[4].ToLong();
    }
    if (data[3] == "-") {
        return data[2].ToLong() - accumulator;
    }
    throw new UnreachableException();
}
