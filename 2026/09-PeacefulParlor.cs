#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;

// https://adventofcode.com/2026/day/9
Test.Run((input, part, expected) => {
    var mainboard = Mainboard.Parse(input);
    mainboard.DeduceTraces();
    int time = mainboard.PrintTime();
    Assert.ActualEqualsExpected(time, expected);
});

class Mainboard(Dictionary<Point, char> tiles, int width, int height) {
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
                if (IsCorner(point, out char tile) || IsOrthogonal(point, out tile)) {
                    tiles[point] = tile;
                }
            }
            if (tiles.Values.Count(Tiles.IsDamaged) == before) {
                break;
            }
            Log();
        }
    }

    bool IsCorner(Point point, out char corner) {
        var deadEnds = new bool[4];
        for (var i = 0; i < Screen.Directions4.Length; i++) {
            var direction = Screen.Directions4[i];
            var neighbor = point + direction;
            if (!tiles.TryGetValue(neighbor, out char tile)) {
                deadEnds[i] = true;
                continue;
            }
            deadEnds[i] = !Tiles.IsDamaged(tile) && !Tiles.HasConnection(tile, direction);
        }
        corner = '\0';
        if (deadEnds.Count(it => it) != 2) {
            return false;
        }
        // RIGHT, LEFT, UP, DOWN
        corner = deadEnds switch {
            [false, true, true, false] => Tiles.TOP_LEFT,
            [true, false, true, false] => Tiles.TOP_RIGHT,
            [false, true, false, true] => Tiles.BOTTOM_LEFT,
            [true, false, false, true] => Tiles.BOTTOM_RIGHT,
            _ => throw new UnreachableException()
        };
        return true;
    }

    bool IsOrthogonal(Point point, out char orthogonal) {
        var connections = new bool[4];
        for (var i = 0; i < Screen.Directions4.Length; i++) {
            var direction = Screen.Directions4[i];
            var neighbor = point + direction;
            if (!tiles.TryGetValue(neighbor, out char tile)) {
                continue;
            }
            connections[i] = Tiles.HasConnection(tile, direction);
        }
        orthogonal = '\0';
        if (connections.Count(it => it) != 2) {
            return false;
        }
        // RIGHT, LEFT, UP, DOWN
        orthogonal = connections switch {
            [false, false, true, true] => Tiles.VERTICAL,
            [true, true, false, false] => Tiles.HORIZONTAL,
            _ => throw new UnreachableException()
        };
        return true;
    }

    void Log() {
        for (var y = 0; y < height; y++) {
            var row = "";
            for (var x = 0; x < width; x++) {
                var point = new Point(x, y);
                row += tiles[point];
            }
            Test.Log(row);
        }
    }

    public int PrintTime() {
        throw new NotImplementedException();
    }
}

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

    public static bool HasConnection(char tile, Point direction) {
        return tile switch {
            VERTICAL => direction == Screen.UP || direction == Screen.DOWN,
            HORIZONTAL => direction == Screen.LEFT || direction == Screen.RIGHT,
            TOP_LEFT => direction == Screen.UP || direction == Screen.LEFT,
            TOP_RIGHT => direction == Screen.UP || direction == Screen.RIGHT,
            BOTTOM_LEFT => direction == Screen.DOWN || direction == Screen.LEFT,
            BOTTOM_RIGHT => direction == Screen.DOWN || direction == Screen.RIGHT,
            _ => false
        };
    }
}
