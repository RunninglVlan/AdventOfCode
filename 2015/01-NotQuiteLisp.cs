#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://everybody.codes/event/2026/quests/16
Test.Run((notes, part, expected) => {
    int result = part switch {
        1 => FinalFloor(notes)
    };
    Assert.ActualEqualsExpected(result, expected);
});
return;

int FinalFloor(string instructions) => instructions.Sum(it => it == '(' ? +1 : -1);
