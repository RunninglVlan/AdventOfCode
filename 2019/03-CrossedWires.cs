#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2019/day/3
Test.Run((input, part, expected) => {
    string[] wires = input.Split(Environment.NewLine);
    Move[][] wireMoves = [.. wires.Select(it => it.Split(',').Select(Move.From).ToArray())];
    HashSet<Point> intersections = [];
    HashSet<Point> path = [];
    var current = Point.ZERO;
    foreach (var move in wireMoves.First()) {
        for (var _ = 0; _ < move.Times; _++) {
            current += move.Direction;
            path.Add(current);
        }
    }
    current = Point.ZERO;
    foreach (var move in wireMoves.Last()) {
        for (var _ = 0; _ < move.Times; _++) {
            current += move.Direction;
            if (path.Contains(current)) {
                intersections.Add(current);
            }
        }
    }
    int closest = intersections.Select(it => Point.ManhattanDistance(it, Point.ZERO)).Min();
    Assert.ActualEqualsExpected(closest, expected);
});

readonly record struct Move(Point Direction, int Times) {
    public static Move From(string move) {
        var direction = Screen.ParseDirection(move[0], arrows: false);
        string times = move[1..];
        return new Move(direction, int.Parse(times));
    }
}
