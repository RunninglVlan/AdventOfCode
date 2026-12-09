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

class Mainboard(Dictionary<Point, Tile> tiles, int width, int height) {
    public static Mainboard Parse(string mainboard) {
        Dictionary<Point, Tile> tiles = [];
        string[] rows = mainboard.Split(Environment.NewLine);
        int height = rows.Length;
        int width = rows[0].Length;
        for (var y = 0; y < height; y++) {
            for (var x = 0; x < width; x++) {
                var point = new Point(x, y);
                tiles[point] = rows[y][x] switch {
                    '#' => Tile.Obstruction,
                    '.' => Tile.Damaged,
                    '|' => Tile.Vertical,
                    '-' => Tile.Horizontal,
                    'F' => Tile.TopLeft,
                    '7' => Tile.TopRight,
                    'L' => Tile.BottomLeft,
                    'J' => Tile.BottomRight,
                    _ => throw new UnreachableException()
                };
            }
        }
        return new Mainboard(tiles, width, height);
    }

    public void DeduceTraces() {
        while (true) {
            int before = tiles.Values.Count(IsDamaged);
            foreach (var (point, _) in tiles.Where(it => it.Value == Tile.Damaged)) {
                if (IsCorner(point, out var corner)) {
                    tiles[point] = corner;
                }
            }
            if (tiles.Values.Count(IsDamaged) == before) {
                break;
            }
            Log();
        }
        return;

        bool IsDamaged(Tile tile) => tile == Tile.Damaged;
    }

    bool IsCorner(Point point, out Tile corner) {
        corner = default;
        var obstructions = new bool[4];
        for (var i = 0; i < Screen.Directions4.Length; i++) {
            var direction = Screen.Directions4[i];
            var neighbor = point + direction;
            if (!tiles.TryGetValue(neighbor, out var tile) || tile == Tile.Obstruction) {
                obstructions[i] = true;
            }
        }
        if (obstructions.Count(it => it) != 2) {
            return false;
        }
        corner = obstructions switch {
            [false, true, true, false] => Tile.TopLeft,
            [true, false, true, false] => Tile.TopRight,
            [false, true, false, true] => Tile.BottomLeft,
            [true, false, false, true] => Tile.BottomRight,
            _ => throw new UnreachableException()
        };
        return true;
    }

    void Log() {
        for (var y = 0; y < height; y++) {
            var row = "";
            for (var x = 0; x < width; x++) {
                var point = new Point(x, y);
                row += tiles[point] switch {
                    Tile.Obstruction => "#",
                    Tile.Damaged => ".",
                    Tile.Vertical => "|",
                    Tile.Horizontal => "-",
                    Tile.TopLeft => "F",
                    Tile.TopRight => "7",
                    Tile.BottomLeft => "L",
                    Tile.BottomRight => "J",
                    _ => throw new UnreachableException()
                };
            }
            Test.Log(row);
        }
    }

    public int PrintTime() {
        throw new NotImplementedException();
    }
}

enum Tile {
    Obstruction,
    Damaged,
    Vertical,
    Horizontal,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}
