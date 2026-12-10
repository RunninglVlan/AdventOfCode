#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs
#:include ../generic/Pathfinding.cs

using System.Diagnostics;

var path = AppContext.GetData("EntryPointFilePath") as string;
string fileName = Path.GetFileNameWithoutExtension(path)!;
Test.CaseFile = $"{fileName}.cases";
Test.LogFile = $"{fileName}.log";
Test.From = "Two";
// https://adventofcode.com/2026/day/9
Test.Run((input, part, expected) => {
    var mainboard = Mainboard.Parse(input);
    mainboard.DeduceTraces();
    // mainboard.Log();
    if (part == 2) {
        mainboard.CompleteLoop();
    }
    long time = mainboard.PrintTime();
    Assert.ActualEqualsExpected(time, expected);
});

class Mainboard(Dictionary<Point, char> tiles, int width, int height) {
    readonly Dictionary<char, int> traceTimes = new() {
        { Tiles.VERTICAL, 2 },
        { Tiles.HORIZONTAL, 3 },
        { Tiles.TOP_LEFT, 5 },
        { Tiles.TOP_RIGHT, 7 },
        { Tiles.BOTTOM_LEFT, 11 },
        { Tiles.BOTTOM_RIGHT, 13 }
    };

    readonly Dictionary<char, Point[]> tileConnections = new() {
        { Tiles.OBSTRUCTION, [] },
        { Tiles.VERTICAL, [Screen.UP, Screen.DOWN] },
        { Tiles.HORIZONTAL, [Screen.LEFT, Screen.RIGHT] },
        { Tiles.TOP_LEFT, [Screen.UP, Screen.LEFT] },
        { Tiles.TOP_RIGHT, [Screen.UP, Screen.RIGHT] },
        { Tiles.BOTTOM_LEFT, [Screen.DOWN, Screen.LEFT] },
        { Tiles.BOTTOM_RIGHT, [Screen.DOWN, Screen.RIGHT] }
    };

    public static Mainboard Parse(string mainboard) {
        Dictionary<Point, char> tiles = [];
        string[] rows = mainboard.Split(Environment.NewLine);
        int height = rows.Length;
        int width = rows[0].Length;
        for (var y = 0; y < height; y++) {
            for (var x = 0; x < width; x++) {
                var point = new Point(x, y);
                tiles[point] = rows[y][x];
            }
        }
        return new Mainboard(tiles, width, height);
    }

    public void DeduceTraces() {
        while (true) {
            int before = tiles.Values.Count(Tiles.IsDamaged);
            foreach (var (point, _) in tiles.Where(it => it.Value == Tiles.DAMAGED)) {
                if (TryDeduce(point, out char tile)) {
                    tiles[point] = tile;
                }
            }
            if (tiles.Values.Count(Tiles.IsDamaged) == before) {
                break;
            }
        }
    }

    bool TryDeduce(Point point, out char corner) {
        var pointConnections = new bool?[4];
        for (var i = 0; i < Screen.Directions4.Length; i++) {
            var direction = Screen.Directions4[i];
            var neighbor = point + direction;
            if (!tiles.TryGetValue(neighbor, out char tile)) {
                pointConnections[i] = false;
                continue;
            }
            if (!tileConnections.TryGetValue(tile, out var connections)) {
                pointConnections[i] = null;
                continue;
            }
            pointConnections[i] = connections.Contains(direction);
        }
        // RIGHT, LEFT, UP, DOWN
        corner = pointConnections switch {
            [_, false, false, _] => Tiles.TOP_LEFT,
            [true, _, _, true] => Tiles.TOP_LEFT,
            [false, _, false, _] => Tiles.TOP_RIGHT,
            [_, true, _, true] => Tiles.TOP_RIGHT,
            [_, false, _, false] => Tiles.BOTTOM_LEFT,
            [true, _, true, _] => Tiles.BOTTOM_LEFT,
            [false, _, _, false] => Tiles.BOTTOM_RIGHT,
            [_, true, true, _] => Tiles.BOTTOM_RIGHT,
            [_, _, true, true] => Tiles.VERTICAL,
            [false, false, _, _] => Tiles.VERTICAL,
            [true, true, _, _] => Tiles.HORIZONTAL,
            [_, _, false, false] => Tiles.HORIZONTAL,
            _ => '\0'
        };
        return corner != 0;
    }

    public void Log() {
        Test.Log();
        for (var y = 0; y < height; y++) {
            var row = "";
            for (var x = 0; x < width; x++) {
                var point = new Point(x, y);
                row += tiles[point];
            }
            Test.Log(row);
        }
    }

    public void CompleteLoop() {
        var stopwatch = Stopwatch.StartNew();
        int damagedStart = tiles.Values.Count(Tiles.IsDamaged);
        var limit = 10;
        TryGetNext(Point.ZERO, out var start);
        TrySolve(start);
        return;

        bool TrySolve(Move current) {
            if (tiles[current.Point] != Tiles.DAMAGED) {
                int currentProgress = damagedStart - tiles.Values.Count(Tiles.IsDamaged);
                if (currentProgress > limit) {
                    Test.Log($"{currentProgress}/{damagedStart}: {stopwatch.ElapsedMilliseconds}ms");
                    limit = currentProgress;
                    stopwatch = Stopwatch.StartNew();
                }
                if (!tiles.Values.Any(Tiles.IsDamaged)) {
                    return true;
                }
                if (!TryGetNext(current.Point, out current)) {
                    return false;
                }
            }
            foreach (char trace in traceTimes.Keys) {
                var traceConnections = tileConnections[trace];
                if (!traceConnections.Contains(current.Direction) || !IsValid(current.Point, trace)) {
                    continue;
                }
                var nextDirection = traceConnections.First(it => it != current.Direction) * -1;
                var next = new Move(current.Point + nextDirection, nextDirection);
                if (!next.Point.InBounds(width, height)) {
                    continue;
                }
                tiles[current.Point] = trace;
                if (TrySolve(next)) {
                    return true;
                }
                tiles[current.Point] = Tiles.DAMAGED;
            }
            return false;
        }
    }

    bool TryGetNext(Point start, out Move nextDamaged) {
        nextDamaged = default;
        var path = Pathfinding<Point>.Shortest(start, it => tiles[it] == Tiles.DAMAGED, Next);
        if (path == null) {
            return false;
        }
        nextDamaged = new Move(path[^1], path[^1] - path[^2]);
        return true;

        IEnumerable<Point> Next(Point current) {
            char tile = tiles[current];
            foreach (var connection in tileConnections[tile]) {
                yield return current + connection * -1;
            }
        }
    }

    bool IsValid(Point point, char tile) {
        var connections = tileConnections[tile];
        foreach (var direction in Screen.Directions4) {
            if (!tiles.TryGetValue(point + direction, out char neighbor) || Tiles.IsDamaged(neighbor)) {
                continue;
            }
            var neighborConnections = tileConnections[neighbor];
            var neighborDirection = direction * -1;
            if (neighborConnections.Contains(direction)) {
                if (!connections.Contains(neighborDirection)) {
                    return false;
                }
            } else if (connections.Contains(neighborDirection)) {
                return false;
            }
        }
        return true;
    }

    public long PrintTime() {
        long sum = 0;
        foreach ((var point, char tile) in tiles) {
            if (!traceTimes.TryGetValue(tile, out int time)) {
                continue;
            }
            sum += time * (1 + point.Y + point.X * 1000);
        }
        return sum;
    }
}

readonly record struct Move(Point Point, Point Direction);

static class Tiles {
    public const char OBSTRUCTION = '#';
    public const char DAMAGED = '.';
    public const char VERTICAL = '|';
    public const char HORIZONTAL = '-';
    public const char TOP_LEFT = 'F';
    public const char TOP_RIGHT = '7';
    public const char BOTTOM_LEFT = 'L';
    public const char BOTTOM_RIGHT = 'J';

    public static bool IsDamaged(char tile) => tile == DAMAGED;
}
