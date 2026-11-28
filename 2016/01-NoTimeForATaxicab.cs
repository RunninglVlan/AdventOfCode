#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2016/day/1
Test.Run((notes, part, expected) => {
    var current = Point.ZERO;
    var direction = Point.UP;
    foreach (string instruction in notes.Split(", ")) {
        direction = instruction[0] == 'L' ? Point.TurnLeft(direction) : Point.TurnRight(direction);
        int times = int.Parse(instruction[1..]);
        for (var _ = 0; _ < times; _++) {
            current += direction;
        }
    }
    int distance = Point.ManhattanDistance(current, Point.ZERO);
    Assert.ActualEqualsExpected(distance, expected);
});
