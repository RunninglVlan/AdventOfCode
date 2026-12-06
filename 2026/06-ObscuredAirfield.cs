#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;

Test.Until = "Two Example";
// https://adventofcode.com/2026/day/6
Test.Run((input, part, expected) => {
    var wires = new Wires();
    wires.Read(input);
    object result = part == 1 ? wires.MiddleId() : wires.Coordinates(2026);
    Assert.ActualEqualsExpected(result, expected);
});

class Wires {
    static readonly Point[] DIRECTIONS = [Screen.RIGHT, Screen.DOWN, Screen.LEFT, Screen.UP];

    readonly Dictionary<int, HashSet<int>> wireConnections = [];
    readonly Dictionary<Point, int> grid = [];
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
        return Point.ZERO;
    }
}
