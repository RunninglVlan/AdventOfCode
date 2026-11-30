#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;

// https://adventofcode.com/2019/day/2
Test.Run((program, part, expected) => {
    var computer = new IntcodeComputer();
    int result = part switch {
        0 => computer.Run(program),
        1 => computer.Run(program, 12, 2),
        _ => FindNounAndVerb(program)
    };
    Assert.ActualEqualsExpected(result, expected);
});
return;

int FindNounAndVerb(string program) {
    const int required = 19690720;
    var computer = new IntcodeComputer();
    for (var noun = 0; noun <= 99; noun++) {
        for (var verb = 0; verb <= 99; verb++) {
            int result = computer.Run(program, noun, verb);
            if (result == required) {
                return 100 * noun + verb;
            }
        }
    }
    throw new UnreachableException();
}

class IntcodeComputer {
    const int HALT = 99;

    readonly Dictionary<int, IInstruction> instructions = new() {
        { 1, new Add() },
        { 2, new Multiply() },
    };

    public int Run(string program, int? value1 = null, int? value2 = null) {
        int[] memory = [.. program.Split(',').Select(int.Parse)];
        if (value1.HasValue) {
            memory[1] = value1.Value;
        }
        if (value2.HasValue) {
            memory[2] = value2.Value;
        }
        var pointer = 0;
        while (memory[pointer] != HALT) {
            int opcode = memory[pointer];
            var instruction = instructions[opcode];
            instruction.Execute(memory, memory[++pointer], memory[++pointer], memory[++pointer]);
            pointer++;
        }
        return memory[0];
    }
}

interface IInstruction {
    void Execute(int[] integers, int a, int b, int result);
}

class Add : IInstruction {
    void IInstruction.Execute(int[] integers, int a, int b, int result) {
        integers[result] = integers[a] + integers[b];
    }
}

class Multiply : IInstruction {
    void IInstruction.Execute(int[] integers, int a, int b, int result) {
        integers[result] = integers[a] * integers[b];
    }
}
