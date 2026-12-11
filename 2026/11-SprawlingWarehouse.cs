#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/StringExtensions.cs

using System.Diagnostics;

// https://adventofcode.com/2026/day/11
Test.Run((input, part, expected) => {
    string[] instructions = input.Split(Environment.NewLine);
    long id = instructions
            .Aggregate<string, long>(2026, (current, it) => Execute(it, current));
    Assert.ActualEqualsExpected(id, expected);
});
return;

long Execute(string instruction, long value) {
    string[] data = instruction.Split(' ');
    if (data[^4] == "if") {
        long operand = data[^1].ToLong();
        string relational = data[^2];
        if (relational == "<" && value >= operand || relational == ">" && value <= operand) {
            return value;
        }
    }
    string arithmetic = data[3];
    return arithmetic switch {
        "+" => value + data[4].ToLong(),
        "-" => data[2].ToLong() - value,
        _ => throw new UnreachableException()
    };
}
