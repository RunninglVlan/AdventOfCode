#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs
#:include ../generic/Pathfinding.cs
#:include ../generic/StateSearchWithCost.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

Test.ExpectedSeparator = "---";
// https://adventofcode.com/2026/day/10
Test.Run((input, part, expected) => {
    string[] gridInput = input.Split(Environment.NewLine + Environment.NewLine);
    long instructions = gridInput
            .Select(Grid.Parse)
            .Aggregate(1L, (current, grid) => current * grid.MoveRobots(part == 2));
    Assert.ActualEqualsExpected(instructions, expected);
});

class Grid : IGameWithCost<RobotState> {
    readonly Dictionary<Point, char> cells;
    readonly StateSearchWithCost<RobotState> stateSearch;

    Grid(Dictionary<Point, char> cells) {
        this.cells = cells;
        stateSearch = new StateSearchWithCost<RobotState>(this);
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

    public int MoveRobots(bool together) {
        var robots = cells.Where(it => it.Value == Cells.ROBOT).Select(it => it.Key);
        return !together ? MoveIndividually(robots) : MoveTogether([.. robots]);
    }

    int MoveIndividually(IEnumerable<Point> robots) {
        Test.Log();
        return robots
                .Select(robot => Pathfinding<Point>.Shortest(robot, it => cells[it] == Cells.SHELTER, Next)!)
                .Select(it => {
                    int instructions = it.Count - 1;
                    Test.Log(instructions);
                    return instructions;
                }).Sum();

        IEnumerable<Point> Next(Point current) {
            foreach (var direction in Screen.Directions4) {
                var next = current + direction;
                if (cells[next] != Cells.CRYSTAL) {
                    yield return next;
                }
            }
        }
    }

    [SuppressMessage("ReSharper", "ConvertIfStatementToReturnStatement")]
    int MoveTogether(Point[] robots) {
        var start = new RobotState(robots);
        if (stateSearch.TryFind(start, out var end)) {
            Test.Log(end.cost);
            return end.cost;
        }
        throw new UnreachableException();
    }

    public bool HasReachedEnd(RobotState state) {
        return state.Robots.All(it => cells[it] == Cells.SHELTER);
    }

    public IEnumerable<(RobotState, int cost)> NextWithCost(RobotState current) {
        foreach (var direction in Screen.Directions4) {
            var moved = false;
            var nextRobots = new Point[current.Robots.Length];
            for (var i = 0; i < current.Robots.Length; i++) {
                var robot = current.Robots[i];
                var nextRobot = robot + direction;
                if (cells[nextRobot] == Cells.CRYSTAL) {
                    nextRobot = robot;
                } else {
                    moved = true;
                }
                nextRobots[i] = nextRobot;
            }
            if (!moved) {
                continue;
            }
            yield return (new RobotState(nextRobots), 1);
        }
    }
}

readonly record struct RobotState(Point[] Robots) {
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
