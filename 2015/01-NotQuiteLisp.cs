#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;

// https://adventofcode.com/2015/day/1
Test.Run((notes, part, expected) => {
    int result = part switch {
        1 => FinalFloor(notes),
        _ => BasementInstruction(notes)
    };
    Assert.ActualEqualsExpected(result, expected);
});
return;

int FinalFloor(string instructions) => instructions.Sum(GoToNextFloor);

int BasementInstruction(string instructions) {
    var floor = 0;
    for (var position = 1; position <= instructions.Length; position++) {
        char instruction = instructions[position - 1];
        floor += GoToNextFloor(instruction);
        if (floor == -1) {
            return position;
        }
    }
    throw new UnreachableException();
}

int GoToNextFloor(char instruction) => instruction == '(' ? +1 : -1;
