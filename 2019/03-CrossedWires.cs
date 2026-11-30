#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2019/day/3
Test.Run((input, part, expected) => {
    string[] wires = input.Split(Environment.NewLine);
    Move[][] wireMoves = [.. wires.Select(it => it.Split(',').Select(Move.From).ToArray())];
    var firstPath = ExpandPath(wireMoves.First());
    var intersections = ExpandPath(wireMoves.Last(), firstPath.ContainsKey);
    int result;
    if (part == 1) {
        result = intersections.Keys.Select(it => Point.ManhattanDistance(it, Point.ZERO)).Min();
    } else {
        result = int.MaxValue;
        foreach ((var point, int steps) in intersections) {
            result = int.Min(result, steps + firstPath[point]);
        }
    }
    Assert.ActualEqualsExpected(result, expected);
});
return;

Dictionary<Point, int> ExpandPath(Move[] moves, Predicate<Point>? validate = null) {
    Dictionary<Point, int> path = [];
    var current = Point.ZERO;
    var steps = 0;
    foreach (var move in moves) {
        for (var _ = 0; _ < move.Times; _++) {
            current += move.Direction;
            steps++;
            if (validate == null || validate(current)) {
                path[current] = steps;
            }
        }
    }
    return path;
}

readonly record struct Move(Point Direction, int Times) {
    public static Move From(string move) {
        var direction = Screen.ParseDirection(move[0], arrows: false);
        string times = move[1..];
        return new Move(direction, int.Parse(times));
    }
}
