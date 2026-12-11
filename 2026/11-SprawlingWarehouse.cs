#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/StringExtensions.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

// todo: combine instructions
// todo: why order of even simple non-conditional instructions matter?
//  i.e., can't reorder acc = acc + -571; acc = -239464 - acc
Test.Local = true;
// https://adventofcode.com/2026/day/11
Test.Run((input, part, expected) => {
    Instruction[] instructions = [.. input.Split(Environment.NewLine).Select(Instruction.Parse)];
    long result;
    if (part == 1) {
        result = Run(2026, instructions);
    } else {
        result = 0;
        for (var i = short.MinValue; i < short.MaxValue; i++) {
            if (Run(i, instructions) == 2026) {
                result++;
            }
        }
    }
    Assert.ActualEqualsExpected(result, expected);
});
return;

long Run(long accumulator, Instruction[] instructions) {
    return instructions.Aggregate(accumulator, (current, it) => it.Execute(current));
}

readonly record struct Instruction(long Operand, Operator Operator, Conditional? Conditional) {
    public static Instruction Parse(string instruction) {
        string[] data = instruction.Split(' ');
        Conditional? conditional = null;
        if (data[^4] == "if") {
            long operand = data[^1].ToLong();
            string relational = data[^2];
            conditional = new Conditional(operand, relational == "<");
        }
        string arithmetic = data[3];
        return arithmetic switch {
            "+" => new Instruction(data[4].ToLong(), Operator.Add, conditional),
            "-" => new Instruction(data[2].ToLong(), Operator.Subtract, conditional),
            _ => throw new UnreachableException()
        };
    }

    [SuppressMessage("ReSharper", "InvertIf")]
    public long Execute(long value) {
        if (Conditional is { } conditional) {
            (long operand, bool lessThan) = conditional;
            if (lessThan && value >= operand || !lessThan && value <= operand) {
                return value;
            }
        }
        return Operator switch {
            Operator.Add => value + Operand,
            Operator.Subtract => Operand - value,
            _ => throw new UnreachableException()
        };
    }
}

enum Operator {
    Add,
    Subtract
}

readonly record struct Conditional(long Operand, bool LessThan);
