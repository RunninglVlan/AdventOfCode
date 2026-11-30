#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2019/day/2
Test.Run((input, part, expected) => {
    var computer = new IntcodeComputer();
    int result = computer.Run(input);
    Assert.ActualEqualsExpected(result, expected);
});

class IntcodeComputer {
    const int HALT = 99;

    readonly Dictionary<int, IOpcode> opcodes = new() {
        { 1, new Add() },
        { 2, new Multiply() },
    };

    public int Run(string input) {
        int[] integers = [.. input.Split(',').Select(int.Parse)];
        var pc = 0;
        while (integers[pc] != HALT) {
            int code = integers[pc];
            var opcode = opcodes[code];
            opcode.Execute(integers, integers[++pc], integers[++pc], integers[++pc]);
            pc++;
        }
        return integers[0];
    }
}

interface IOpcode {
    void Execute(int[] integers, int a, int b, int result);
}

class Add : IOpcode {
    void IOpcode.Execute(int[] integers, int a, int b, int result) {
        integers[result] = integers[a] + integers[b];
    }
}

class Multiply : IOpcode {
    void IOpcode.Execute(int[] integers, int a, int b, int result) {
        integers[result] = integers[a] * integers[b];
    }
}
