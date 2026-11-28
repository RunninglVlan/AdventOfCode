#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2016/day/1
Test.Run((notes, part, expected) => {
    string[] instructions = notes.Split(", ");
    var target = FollowToTarget(instructions, part == 2);
    int distance = Point.ManhattanDistance(target, Point.ZERO);
    Assert.ActualEqualsExpected(distance, expected);
});
return;

Point FollowToTarget(string[] instructions, bool stopAtLocationVisitedTwice = false) {
    var current = Point.ZERO;
    HashSet<Point> visited = [current];
    var direction = Point.UP;
    foreach (string instruction in instructions) {
        direction = instruction[0] == 'L' ? Point.TurnLeft(direction) : Point.TurnRight(direction);
        int times = int.Parse(instruction[1..]);
        for (var _ = 0; _ < times; _++) {
            current += direction;
            if (stopAtLocationVisitedTwice && !visited.Add(current)) {
                return current;
            }
        }
    }
    return current;
}
