#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2019/day/2
Test.Run((program, part, expected) => {
    var computer = new IntcodeComputer();
    int result = computer.Run(program);
    Assert.ActualEqualsExpected(result, expected);
});

class IntcodeComputer {
    const int HALT = 99;

    readonly Dictionary<int, IInstruction> instructions = new() {
        { 1, new Add() },
        { 2, new Multiply() },
    };

    public int Run(string program) {
        int[] memory = [.. program.Split(',').Select(int.Parse)];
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
