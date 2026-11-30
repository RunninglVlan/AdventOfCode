#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2019/day/3
Test.Run((input, part, expected) => {
    string[] wires = input.Split(Environment.NewLine);
    Move[][] wireMoves = [.. wires.Select(it => it.Split(',').Select(Move.From).ToArray())];
    var firstPath = ExpandPath(wireMoves.First());
    var intersections = ExpandPath(wireMoves.Last(), firstPath.Contains);
    int closest = intersections.Select(it => Point.ManhattanDistance(it, Point.ZERO)).Min();
    Assert.ActualEqualsExpected(closest, expected);
});
return;

HashSet<Point> ExpandPath(Move[] moves, Predicate<Point>? validate = null) {
    HashSet<Point> path = [];
    var current = Point.ZERO;
    foreach (var move in moves) {
        for (var _ = 0; _ < move.Times; _++) {
            current += move.Direction;
            if (validate == null || validate(current)) {
                path.Add(current);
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
