#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2017/day/2
Test.Run((notes, part, expected) => {
    int target = int.Parse(notes);
    var current = Point.ZERO;
    var direction = Point.RIGHT;
    HashSet<Point> visited = [current];
    while (visited.Count < target) {
        current += direction;
        visited.Add(current);
        while (true) {
            var leftDirection = Point.TurnLeft(direction);
            if (visited.Contains(current + leftDirection)) {
                break;
            }
            direction = leftDirection;
        }
    }
    int distance = Point.ManhattanDistance(current, Point.ZERO);
    Assert.ActualEqualsExpected(distance, expected);
});
