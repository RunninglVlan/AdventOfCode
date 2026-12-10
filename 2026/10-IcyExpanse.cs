#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs
#:include ../generic/Pathfinding.cs

Test.ExpectedSeparator = "---";
// https://adventofcode.com/2026/day/10
Test.Run((input, part, expected) => {
    string[] gridInput = input.Split(Environment.NewLine + Environment.NewLine);
    long instructions = gridInput
            .Select(Grid.Parse)
            .Aggregate(1L, (current, grid) => current * grid.MoveRobots());
    Assert.ActualEqualsExpected(instructions, expected);
});

class Grid(Dictionary<Point, char> cells) {
    public static Grid Parse(string grid) {
        Dictionary<Point, char> cells = [];
        string[] rows = grid.Split(Environment.NewLine);
        int height = rows.Length;
        int width = rows[0].Length;
        for (var y = 0; y < height; y++) {
            for (var x = 0; x < width; x++) {
                var point = new Point(x, y);
                cells[point] = rows[y][x];
            }
        }
        return new Grid(cells);
    }

    public int MoveRobots() {
        var instructions = 0;
        foreach ((var robot, char _) in cells.Where(it => it.Value == Cells.ROBOT)) {
            var path = Pathfinding<Point>.Shortest(robot, it => cells[it] == Cells.SHELTER, Next)!;
            instructions += path.Count - 1;
        }
        return instructions;

        IEnumerable<Point> Next(Point current) {
            foreach (var direction in Screen.Directions4) {
                var next = current + direction;
                if (cells[next] != Cells.CRYSTAL) {
                    yield return next;
                }
            }
        }
    }
}

static class Cells {
    public const char CRYSTAL = '#';
    public const char ROBOT = '@';
    public const char SHELTER = 'S';
}
