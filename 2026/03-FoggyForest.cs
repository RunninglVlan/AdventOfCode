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
        for (var yTop = 0; yTop < height; yTop++) {
            for (var xLeft = 0; xLeft < width; xLeft++) {
                if (rows[yTop][xLeft] != TREE) {
                    continue;
                }
                Test.Log($"TL: ({xLeft}, {yTop})");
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
            Test.Log($"TR: ({xRight}, {yTop})", 1);
            for (int yBottom = yTop + 1; yBottom < height; yBottom++) {
                if (rows[yBottom][xRight] == TREE && rows[yBottom][xLeft] == TREE) {
                    Test.Log($"found - BR: ({xRight}, {yBottom}), BL: ({xLeft}, {yBottom})", 2);
                    treeSquares++;
                }
            }
        }
        return treeSquares;
    }
}
