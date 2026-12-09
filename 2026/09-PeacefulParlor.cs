#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

Test.LogEnabled = false;
// https://adventofcode.com/2026/day/9
Test.Run((input, part, expected) => {
    var mainboard = Mainboard.Parse(input);
    mainboard.Log();
    mainboard.DeduceTraces();
    Test.Log();
    mainboard.Log();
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
        var connections = new bool?[4];
        for (var i = 0; i < Screen.Directions4.Length; i++) {
            var direction = Screen.Directions4[i];
            var neighbor = point + direction;
            if (!tiles.TryGetValue(neighbor, out char tile)) {
                connections[i] = false;
                continue;
            }
            connections[i] = Tiles.HasConnection(tile, direction);
        }
        // RIGHT, LEFT, UP, DOWN
        corner = connections switch {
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
        for (var y = 0; y < height; y++) {
            var row = "";
            for (var x = 0; x < width; x++) {
                var point = new Point(x, y);
                row += tiles[point];
            }
            Test.Log(row);
        }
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

    public static bool? HasConnection(char tile, Point direction) {
        return tile switch {
            DAMAGED => null,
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
