#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2026/day/3
Test.Run((input, part, expected) => {
    string[] rows = input.Split(Environment.NewLine);
    var grid = new Grid(rows);
    int squares = grid.Squares();
    Assert.ActualEqualsExpected(squares, expected);
});

class Grid(string[] rows) {
    const char TREE = '#';

    readonly int width = rows[0].Length, height = rows.Length;

    public int Squares() {
        var squares = 0;
        for (var yTop = 0; yTop < height - 1; yTop++) {
            for (var xLeft = 0; xLeft < width - 1; xLeft++) {
                if (rows[yTop][xLeft] != TREE) {
                    continue;
                }
                var p1 = new Point(xLeft, yTop);
                squares += TreeSquares(p1);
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
}
