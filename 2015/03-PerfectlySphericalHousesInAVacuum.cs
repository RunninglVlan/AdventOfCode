#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2015/day/3
Test.Run((notes, part, expected) => {
    int housesVisited = part switch {
        1 => DeliverPresents(notes),
        _ => DeliverPresentsWithRobo(notes)
    };
    Assert.ActualEqualsExpected(housesVisited, expected);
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

int DeliverPresentsWithRobo(string directions) {
    (Point santa, Point robo) current = (Point.ZERO, Point.ZERO);
    HashSet<Point> visited = [current.santa];
    for (var i = 0; i < directions.Length;) {
        char direction = directions[i++];
        current.santa += Screen.ParseDirection(direction);
        visited.Add(current.santa);
        direction = directions[i++];
        current.robo += Screen.ParseDirection(direction);
        visited.Add(current.robo);
    }
    return visited.Count;
}
