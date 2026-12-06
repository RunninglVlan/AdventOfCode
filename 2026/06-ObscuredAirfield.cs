#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;

Test.From = "Two Example";
Test.Until = "Two";
// https://adventofcode.com/2026/day/6
Test.Run((input, part, expected) => {
    var wires = new Wires();
    wires.Read(input);
    object result = part == 1 ? wires.MiddleId() : wires.Coordinates(7);
    Assert.ActualEqualsExpected(result, expected);
});

class Wires {
    static readonly Point[] DIRECTIONS = [Screen.RIGHT, Screen.DOWN, Screen.LEFT, Screen.UP];

    static readonly Dictionary<int, Point> CORRECT_ORIENTATION = new() {
        { 1, new Point(11, 20) },
        { 2, new Point(10, 22) },
        { 3, new Point(12, 20) }
    };

    readonly Dictionary<int, HashSet<int>> wireConnections = [];
    Dictionary<Point, int> grid = [];
    int length;

    public void Read(string wires) {
        foreach (string wire in wires.Split(Environment.NewLine)) {
            string[] data = wire.Split('-');
            int sourceId = int.Parse(data.First());
            var sourceConnections = Connections(sourceId);
            var connections = data.Last().Split(',').Select(int.Parse);
            foreach (int targetId in connections) {
                var targetConnections = Connections(targetId);
                sourceConnections.Add(targetId);
                targetConnections.Add(sourceId);
            }
        }
        BuildGrid();
        return;

        HashSet<int> Connections(int id) {
            if (!wireConnections.TryGetValue(id, out var connections)) {
                wireConnections[id] = connections = [];
            }
            return connections;
        }
    }

    void BuildGrid() {
        var point = Point.ZERO;
        while (wireConnections.Count > 1) {
            point = BuildEdge(point);
        }
        grid[point] = wireConnections.First().Key;
        length = grid.Max(it => it.Key.X) + 1 - grid.Min(it => it.Key.X);
    }

    Point BuildEdge(Point point) {
        var corners = wireConnections.Where(it => IsCorner(it.Value)).Select(it => it.Key).ToList();
        HashSet<int> edges = [];
        var direction = 0;
        var previous = 0;
        int current = corners.First();
        while (corners.Count > 0) {
            AddWire(current);
            current = Next(ref previous, current);
            if (!IsCorner(wireConnections[current])) {
                continue;
            }
            corners.Remove(current);
            direction++;
        }
        Cut(edges);
        point = new Point(point.X + 1, point.Y + 1);
        return point;

        void AddWire(int id) {
            grid[point] = id;
            edges.Add(id);
            direction %= DIRECTIONS.Length;
            point += DIRECTIONS[direction];
        }
    }

    int Next(ref int previous, int current) {
        foreach (int next in wireConnections[current]) {
            var nextConnections = wireConnections[next];
            if (next == previous || !IsCorner(nextConnections) && !IsEdge(nextConnections)) {
                continue;
            }
            previous = current;
            return next;
        }
        throw new UnreachableException();
    }

    static bool IsCorner(HashSet<int> connections) => connections.Count == 2;
    static bool IsEdge(HashSet<int> connections) => connections.Count == 3;

    void Cut(HashSet<int> edges) {
        HashSet<int> cutConnections = [];
        foreach (int id in edges) {
            var connections = wireConnections[id];
            wireConnections.Remove(id);
            cutConnections.UnionWith(connections);
        }
        foreach (int cutConnection in cutConnections) {
            if (!wireConnections.TryGetValue(cutConnection, out var connections)) {
                continue;
            }
            connections.ExceptWith(edges);
        }
    }

    public object MiddleId() {
        return grid[new Point(length / 2, length / 2)];
    }

    public object Coordinates(int id) {
        for (var i = 0; i < 2; i++) {
            PrintGrid();
            if (PrintGrid(true)) {
                Test.Log("found");
                break;
            }
            var rotated = TurnGridRight();
            grid = FlipGridY();
            Test.Log("flipped");
            PrintGrid();
            if (PrintGrid(true)) {
                Test.Log("found");
                break;
            }
            Test.Log("rotated");
            grid = rotated;
        }
        var point1 = grid.First(it => it.Value == 1).Key;
        var shift = CORRECT_ORIENTATION[1] - point1;
        return shift + grid.First(it => it.Value == id).Key;
    }

    bool PrintGrid(bool use1Shift = false) {
        Point shift = default;
        if (use1Shift) {
            Test.Log("with 1 shift", 1);
            var point1 = grid.First(it => it.Value == 1).Key;
            shift = CORRECT_ORIENTATION[1] - point1;
        }
        var matches = 0;
        for (var y = 0; y < length; y++) {
            var row = "";
            for (var x = 0; x < length; x++) {
                var point = new Point(x, y);
                int id = grid[point];
                var shifted = shift + point;
                if (CORRECT_ORIENTATION.TryGetValue(id, out var expectedPoint) && expectedPoint == shifted) {
                    matches++;
                }
                row += $"{id} {shifted}\t";
            }
            Test.Log(row);
            Test.Log();
        }
        return CORRECT_ORIENTATION.Count == matches;
    }

    Dictionary<Point, int> TurnGridRight() {
        Dictionary<Point, int> rotated = [];
        var shift = new Point(length - 1, 0);
        foreach ((var point, int id) in grid) {
            rotated.Add(shift + Screen.TurnRight(point), id);
        }
        return rotated;
    }

    Dictionary<Point, int> FlipGridY() {
        Dictionary<Point, int> flipped = [];
        for (var y = 0; y < length; y++) {
            for (var x = 0; x < length; x++) {
                var point = new Point(x, y);
                int id = grid[point];
                flipped.Add(point with { Y = length - 1 - y }, id);
            }
        }
        return flipped;
    }
}
