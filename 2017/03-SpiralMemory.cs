#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2017/day/2
Test.Run((notes, part, expected) => {
    int target = int.Parse(notes);
    (Point point, Point direction) current = (Point.ZERO, Point.RIGHT);
    HashSet<Point> spiralGrid = [current.point,];
    while (spiralGrid.Count < target) {
        current.point += current.direction;
        spiralGrid.Add(current.point);
        while (!spiralGrid.Contains(current.point + Point.TurnLeft(current.direction))) {
            current.direction = Point.TurnLeft(current.direction);
        }
    }
    int distance = Point.ManhattanDistance(current.point, Point.ZERO);
    Assert.ActualEqualsExpected(distance, expected);
});
