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
                squares += TreeSquares(xLeft, yTop);
            }
        }
        return squares;
    }

    int TreeSquares(int xLeft, int yTop) {
        var treeSquares = 0;
        for (int xRight = xLeft + 1; xRight < width; xRight++) {
            if (rows[yTop][xRight] != TREE) {
                continue;
            }
            int side = xRight - xLeft;
            int yBottom = yTop + side;
            if (yBottom >= height) {
                continue;
            }
            if (rows[yBottom][xRight] == TREE && rows[yBottom][xLeft] == TREE) {
                treeSquares++;
            }
        }
        return treeSquares;
    }
}
