#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;

// https://everybody.codes/event/2026/quests/16
Test.Run((notes, part, expected) => {
    int result = part switch {
        1 => FinalFloor(notes),
        _ => BasementInstruction(notes)
    };
    Assert.ActualEqualsExpected(result, expected);
});
return;

int FinalFloor(string instructions) => instructions.Sum(it => it == '(' ? +1 : -1);

int BasementInstruction(string instructions) {
    var floor = 0;
    for (var position = 1; position <= instructions.Length; position++) {
        char instruction = instructions[position - 1];
        floor += instruction == '(' ? +1 : -1;
        if (floor == -1) {
            return position;
        }
    }
    throw new UnreachableException();
}
