#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2017/day/2
Test.Run((notes, part, expected) => {
    int target = int.Parse(notes);
    var current = Point.ZERO;
    var direction = Point.RIGHT;
    HashSet<Point> spiralGrid = [current];
    while (spiralGrid.Count < target) {
        current += direction;
        spiralGrid.Add(current);
        while (!spiralGrid.Contains(current + Point.TurnLeft(direction))) {
            direction = Point.TurnLeft(direction);
        }
    }
    int distance = Point.ManhattanDistance(current, Point.ZERO);
    Assert.ActualEqualsExpected(distance, expected);
});
