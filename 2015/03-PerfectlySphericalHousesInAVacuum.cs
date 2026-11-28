#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2015/day/3
Test.Run((notes, part, expected) => {
    var current = Point.ZERO;
    HashSet<Point> visited = [current];
    foreach (char direction in notes) {
        current += direction switch {
            '^' => Point.UP,
            'v' => Point.DOWN,
            '>' => Point.RIGHT,
            _ => Point.LEFT
        };
        visited.Add(current);
    }
    Assert.ActualEqualsExpected(visited.Count, expected);
});
