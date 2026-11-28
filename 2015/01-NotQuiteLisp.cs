#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://everybody.codes/event/2026/quests/16
Test.Run((instructions, part, expected) => {
    int floor = instructions.Sum(it => it == '(' ? +1 : -1);
    Assert.ActualEqualsExpected(floor, expected);
});
