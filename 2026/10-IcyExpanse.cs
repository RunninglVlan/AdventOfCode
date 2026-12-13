#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs
#:include ../generic/Pathfinding.cs
#:include ../generic/CostBeamSearch.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

// todo: improve perf - currently getting p2 result takes minutes
// todo: use accumulated cost instead of individual level cost?
// todo: ask ai for cost beam search review?
//  i'm not exactly using max levels
//  i should at least return state on last level as before
// todo: remove debug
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

class Grid : CostBeamSearch<RobotState>.IGame {
    readonly Dictionary<Point, char> cells;
    readonly CostBeamSearch<RobotState> stateSearch;
    readonly List<List<Point>> robotPaths = [];
    int Robots => robotPaths.Count;

    Grid(Dictionary<Point, char> cells) {
        this.cells = cells;
        stateSearch = new CostBeamSearch<RobotState>(this, 1_000_000);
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
        var start = new RobotState(robots, new int[robots.Length], 0);
        if (stateSearch.TryFind(start, int.MaxValue, out var end)) {
            Test.Log(end.Instructions);
            return end.Instructions;
        }
        throw new UnreachableException();
    }

    public bool HasReachedEnd(RobotState state) {
        return state.Robots.All(it => cells[it] == Cells.SHELTER);
    }

    public IEnumerable<(RobotState, int cost)> Next(RobotState current, int _) {
        foreach (var direction in Screen.Directions4) {
            var moved = false;
            int cost = Robots;
            var nextRobots = new Point[Robots];
            int[] nextPathIndices = [.. current.PathIndices];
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
                        cost--;
                    }
                }
                nextRobots[i] = nextRobot;
            }
            if (!moved) {
                continue;
            }
            var next = new RobotState(nextRobots, nextPathIndices, current.Instructions + 1);
            yield return (next, cost);
        }
    }
}

readonly record struct RobotState(Point[] Robots, int[] PathIndices, int Instructions) {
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
}

static class Cells {
    public const char CRYSTAL = '#';
    public const char ROBOT = '@';
    public const char SHELTER = 'S';
}
