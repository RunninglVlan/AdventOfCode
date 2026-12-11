#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs
#:include ../generic/Pathfinding.cs
#:include ../generic/CostStateSearch.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

Test.From = "Two Example";
Test.Until = "Two";
Test.ExpectedSeparator = "---";
// https://adventofcode.com/2026/day/10
Test.Run((input, part, expected) => {
    string[] gridInput = input.Split(Environment.NewLine + Environment.NewLine);
    long instructions = 1;
    foreach (var grid in gridInput.Select(Grid.Parse)) {
        grid.FindRobotPaths();
        instructions *= grid.MoveRobots(part == 2);
    }
    Assert.ActualEqualsExpected(instructions, expected);
});

class Grid : CostStateSearch<RobotState>.IGame {
    readonly Dictionary<Point, char> cells;
    readonly CostStateSearch<RobotState> stateSearch;
    readonly List<List<Point>> robotPaths = [];
    int Robots => robotPaths.Count;

    Grid(Dictionary<Point, char> cells) {
        this.cells = cells;
        stateSearch = new CostStateSearch<RobotState>(this);
    }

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

    public void FindRobotPaths() {
        var robots = cells.Where(it => it.Value == Cells.ROBOT).Select(it => it.Key);
        foreach (var robot in robots) {
            var path = Pathfinding<Point>.Shortest(robot, it => cells[it] == Cells.SHELTER, NextCell)!;
            robotPaths.Add(path);
        }
        return;

        IEnumerable<Point> NextCell(Point current) => Screen.Directions4
                .Select(it => current + it)
                .Where(it => cells[it] != Cells.CRYSTAL);
    }

    public long MoveRobots(bool together) {
        return !together ? robotPaths.Sum(it => it.Count - 1) : MoveTogether();
    }

    [SuppressMessage("ReSharper", "ConvertIfStatementToReturnStatement")]
    int MoveTogether() {
        var robots = robotPaths.Select(it => it.First()).ToArray();
        var start = new RobotState(robots, new int[robots.Length], []);
        if (stateSearch.TryFind(start, out var end)) {
            Test.Log(end.cost);
            return end.cost;
        }
        throw new UnreachableException();
    }

    public bool HasReachedEnd(RobotState state) {
        return state.Robots.All(it => cells[it] == Cells.SHELTER);
    }

    public IEnumerable<(RobotState, int cost)> Next(RobotState current) {
        foreach (var direction in NextDirections(current)) {
            var moved = false;
            var nextRobots = new Point[Robots];
            var nextPathIndices = new int[Robots];
            for (var i = 0; i < Robots; i++) {
                var robot = current.Robots[i];
                var nextRobot = robot + direction;
                if (cells[nextRobot] == Cells.CRYSTAL) {
                    nextRobot = robot;
                } else {
                    moved = true;
                    var path = robotPaths[i];
                    int currentIndex = current.PathIndices[i];
                    int nextIndex = currentIndex + 1;
                    if (nextIndex < path.Count && nextRobot == path[nextIndex]) {
                        nextPathIndices[i] = nextIndex;
                    }
                }
                nextRobots[i] = nextRobot;
            }
            if (!moved) {
                continue;
            }
            yield return (new RobotState(nextRobots, nextPathIndices, [.. current.Directions, direction]), 1);
        }
    }

    IEnumerable<Point> NextDirections(RobotState current) {
        for (var i = 0; i < Robots; i++) {
            var robot = current.Robots[i];
            var path = robotPaths[i];
            int currentIndex = current.PathIndices[i];
            if (robot != path[currentIndex]) {
                var returnDirection = path[currentIndex] - robot;
                var normalized = new Point(Math.Sign(returnDirection.X), Math.Sign(returnDirection.Y));
                yield return normalized;
                continue;
            }
            int nextIndex = currentIndex + 1;
            if (nextIndex >= path.Count) {
                continue;
            }
            var nextDirection = path[nextIndex] - robot;
            yield return nextDirection;
        }
    }
}

readonly record struct RobotState(Point[] Robots, int[] PathIndices, List<Point> Directions) {
    public bool Equals(RobotState other) {
        return Robots.SequenceEqual(other.Robots);
    }

    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(Robots.Length);
        foreach (var robot in Robots) {
            hash.Add(robot);
        }
        return hash.ToHashCode();
    }

    public override string ToString() => string.Concat(Directions.Select(ToString));

    static string ToString(Point direction) => direction switch {
        _ when direction == Screen.UP => "U",
        _ when direction == Screen.DOWN => "D",
        _ when direction == Screen.LEFT => "L",
        _ when direction == Screen.RIGHT => "R",
        _ => throw new ArgumentException($"Unsupported direction: {direction}")
    };
}

static class Cells {
    public const char CRYSTAL = '#';
    public const char ROBOT = '@';
    public const char SHELTER = 'S';
}
