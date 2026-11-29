#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2017/day/3
Test.Run((notes, part, expected) => {
    int target = int.Parse(notes);
    (Point point, Point direction) current = (Point.ZERO, Point.RIGHT);
    Dictionary<Point, int> spiralGrid = new() { { current.point, 1 } };
    Func<bool> endPredicate = part == 1
            ? () => spiralGrid.Count >= target
            : () => spiralGrid[current.point] >= target;
    while (!endPredicate()) {
        current.point += current.direction;
        int value = part == 1 ? 1 : SumNeighbors(current.point);
        spiralGrid.Add(current.point, value);
        while (!spiralGrid.ContainsKey(current.point + Point.TurnLeft(current.direction))) {
            current.direction = Point.TurnLeft(current.direction);
        }
    }
    int result = part == 1
            ? Point.ManhattanDistance(current.point, Point.ZERO)
            : spiralGrid[current.point];
    Assert.ActualEqualsExpected(result, expected);
    return;

    int SumNeighbors(Point point) => Point.Directions8
            .Select(it => point + it)
            .Select(it => spiralGrid.GetValueOrDefault(it))
            .Sum();
});
