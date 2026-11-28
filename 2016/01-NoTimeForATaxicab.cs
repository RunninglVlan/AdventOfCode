#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2016/day/1
Test.Run((notes, part, expected) => {
    string[] instructions = notes.Split(", ");
    var destination = part switch {
        1 => FollowToTarget(instructions),
        _ => StopAtLocationVisitedTwice(instructions)
    };
    int distance = Point.ManhattanDistance(destination, Point.ZERO);
    Assert.ActualEqualsExpected(distance, expected);
});
return;

Point FollowToTarget(string[] instructions) {
    var current = Point.ZERO;
    var direction = Point.UP;
    foreach (string instruction in instructions) {
        direction = Turn(direction, instruction[0]);
        int times = int.Parse(instruction[1..]);
        for (var _ = 0; _ < times; _++) {
            current += direction;
        }
    }
    return current;
}

Point StopAtLocationVisitedTwice(string[] instructions) {
    var current = Point.ZERO;
    HashSet<Point> visited = [current];
    var direction = Point.UP;
    foreach (string instruction in instructions) {
        direction = Turn(direction, instruction[0]);
        int times = int.Parse(instruction[1..]);
        for (var _ = 0; _ < times; _++) {
            current += direction;
            if (!visited.Add(current)) {
                return current;
            }
        }
    }
    return current;
}

Point Turn(Point direction, char d) => d == 'L' ? Point.TurnLeft(direction) : Point.TurnRight(direction);
