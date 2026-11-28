#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2015/day/3
Test.Run((notes, part, expected) => {
    int result = part switch {
        1 => DeliverPresents(notes),
        _ => 0
    };
    Assert.ActualEqualsExpected(result, expected);
});
return;

int DeliverPresents(string directions) {
    var current = Point.ZERO;
    HashSet<Point> visited = [current];
    foreach (char direction in directions) {
        current += Screen.ParseDirection(direction);
        visited.Add(current);
    }
    return visited.Count;
}
