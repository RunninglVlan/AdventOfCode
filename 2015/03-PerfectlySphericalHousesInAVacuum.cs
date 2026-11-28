#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2015/day/3
Test.Run((notes, part, expected) => {
    int housesVisited = DeliverPresents(notes, part == 2);
    Assert.ActualEqualsExpected(housesVisited, expected);
});
return;

int DeliverPresents(string directions, bool withRobo) {
    (Point santa, Point robo) current = (Point.ZERO, Point.ZERO);
    HashSet<Point> visited = [current.santa];
    for (var i = 0; i < directions.Length;) {
        char direction = directions[i++];
        current.santa += Screen.ParseDirection(direction);
        visited.Add(current.santa);
        if (!withRobo) {
            continue;
        }
        direction = directions[i++];
        current.robo += Screen.ParseDirection(direction);
        visited.Add(current.robo);
    }
    return visited.Count;
}
