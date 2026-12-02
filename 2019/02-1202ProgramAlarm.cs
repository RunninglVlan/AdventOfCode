#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include IntcodeComputer.cs

using System.Diagnostics;

// https://adventofcode.com/2019/day/2
var computer = new IntcodeComputer();
Test.Run((program, part, expected) => {
    int result = part == 1
            ? computer.Run(program, 12, 2)
            : FindNounAndVerb(program);
    Assert.ActualEqualsExpected(result, expected);
});
return;

int FindNounAndVerb(string program) {
    const int required = 19690720;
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
