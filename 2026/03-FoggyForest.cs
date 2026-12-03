#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2026/day/3
Test.Run((input, part, expected) => {
    string[] rows = input.Split(Environment.NewLine);
    var grid = new Grid(rows);
    int squares = grid.Squares(part == 2);
    Assert.ActualEqualsExpected(squares, expected);
});

class Grid(string[] rows) {
    const char TREE = '#';

    readonly int width = rows[0].Length, height = rows.Length;

    public int Squares(bool rotate) {
        var squares = 0;
        for (var yTop = 0; yTop < height - 1; yTop++) {
            for (var xLeft = 0; xLeft < width - 1; xLeft++) {
                if (rows[yTop][xLeft] != TREE) {
                    continue;
                }
                var p1 = new Point(xLeft, yTop);
                squares += TreeSquares(p1);
                if (rotate) {
                    squares += TreeRotatedSquares(p1);
                }
            }
        }
        return squares;
    }

    int TreeSquares(Point p1) {
        var treeSquares = 0;
        for (int xRight = p1.X + 1; xRight < width; xRight++) {
            if (rows[p1.Y][xRight] != TREE) {
                continue;
            }
            int side = xRight - p1.X;
            int yBottom = p1.Y + side;
            if (yBottom >= height) {
                continue;
            }
            if (rows[yBottom][xRight] == TREE && rows[yBottom][p1.X] == TREE) {
                treeSquares++;
            }
        }
        return treeSquares;
    }

    int TreeRotatedSquares(Point p1) {
        var treeSquares = 0;
        // todo: update max xRight, yRight
        // i think i need to subtract 1 from max each iteration
        for (int yRight = p1.Y + 1; yRight < height; yRight++) {
            for (int xRight = p1.X + 1; xRight < width; xRight++) {
                if (rows[yRight][xRight] != TREE) {
                    continue;
                }
                var p2 = new Point(xRight, yRight);
                var shift = p2 - p1;
                var rotation = Screen.TurnRight(shift);
                var p3 = p2 + rotation;
                var p4 = p1 + rotation;
                if (!p3.InBounds(width, height) || !p4.InBounds(width, height)) {
                    continue;
                }
                if (rows[p3.Y][p3.X] == TREE && rows[p4.Y][p4.X] == TREE) {
                    treeSquares++;
                }
            }
        }
        return treeSquares;
    }
}
