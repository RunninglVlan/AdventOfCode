#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2019/day/3
Test.Run((input, part, expected) => {
    string[] wires = input.Split(Environment.NewLine);
    Move[][] wireMoves = [.. wires.Select(it => it.Split(',').Select(Move.From).ToArray())];
    var firstPath = ExpandPath(wireMoves.First(), (path, next) => path.Add(next));
    var intersections = ExpandPath(wireMoves.Last(), (path, next) => {
        if (firstPath.Contains(next)) {
            path.Add(next);
        }
    });
    int closest = intersections.Select(it => Point.ManhattanDistance(it, Point.ZERO)).Min();
    Assert.ActualEqualsExpected(closest, expected);
});
return;

HashSet<Point> ExpandPath(Move[] moves, Action<HashSet<Point>, Point> onNext) {
    HashSet<Point> path = [];
    var current = Point.ZERO;
    foreach (var move in moves) {
        for (var _ = 0; _ < move.Times; _++) {
            current += move.Direction;
            onNext(path, current);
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
