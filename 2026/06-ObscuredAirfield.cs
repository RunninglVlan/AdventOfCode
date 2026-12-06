#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;

// https://adventofcode.com/2026/day/6
Test.Run((input, part, expected) => {
    var wires = new Wires();
    wires.Read(input);
    object result = part == 1 ? wires.MiddleId() : wires.Coordinates(2026);
    Assert.ActualEqualsExpected(result, expected);
});

class Wires {
    static readonly Point[] DIRECTIONS = [Screen.RIGHT, Screen.DOWN, Screen.LEFT, Screen.UP];

    static readonly Dictionary<int, Point> CORRECT_ORIENTATION = new() {
        { 1, new Point(47, 30) },
        { 2, new Point(29, 59) },
        { 3, new Point(56, 35) }
    };

    readonly Dictionary<int, HashSet<int>> gridConnections = [];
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
        Test.Log($"added wire {wireConnections.First().Key} at {point}");
        length = grid.Max(it => it.Key.X) + 1 - grid.Min(it => it.Key.X);
    }

    Point BuildEdge(Point point) {
        var corners = wireConnections.Where(it => IsCorner(it.Value)).Select(it => it.Key).ToList();
        HashSet<int> edges = [];
        var direction = 0;
        var previous = 0;
        // this corner needs to be nearby first corner
        int current = FirstCorner(corners, point);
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
            Test.Log($"added wire {id} at {point}");
            edges.Add(id);
            direction %= DIRECTIONS.Length;
            point += DIRECTIONS[direction];
        }
    }

    int FirstCorner(List<int> corners, Point point) {
        var previous = point - new Point(1, 1);
        if (!grid.TryGetValue(previous, out int id)) {
            return corners.First();
        }
        foreach (int edge in gridConnections[id]) {
            foreach (int corner in corners) {
                if (gridConnections[edge].Contains(corner)) {
                    return corner;
                }
            }
        }
        throw new UnreachableException();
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
            gridConnections[id] = connections;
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
        Test.Log(WirePoint(1) - WirePoint(2));
        Test.Log(WirePoint(1) - WirePoint(3));
        Test.Log(CORRECT_ORIENTATION[1] - CORRECT_ORIENTATION[2]);
        Test.Log(CORRECT_ORIENTATION[1] - CORRECT_ORIENTATION[3]);
        Test.Log("original");
        for (var y = 0; y < length; y++) {
            var row = "";
            for (var x = 0; x < length; x++) {
                var point = new Point(x, y);
                row += $"{grid[point]} {point}\t";
            }
            Test.Log(row);
        }
        Test.Log();
        for (var i = 0; i < 4; i++) {
            PrintGrid();
            var offset = CORRECT_ORIENTATION[1] - WirePoint(1);
            Test.Log($"offset: {offset}", 1);
            var matches = 0;
            foreach ((int light, var point) in CORRECT_ORIENTATION) {
                if (point == offset + WirePoint(light)) {
                    matches++;
                    Test.Log($"{light} matches", 1);
                }
            }
            if (matches == CORRECT_ORIENTATION.Count) {
                return offset + WirePoint(id);
            }
            grid = TurnGridRight();
        }
        Test.Log("flippedY");
        grid = FlipGridY();
        for (var i = 0; i < 4; i++) {
            PrintGrid();
            var offset = CORRECT_ORIENTATION[1] - WirePoint(1);
            Test.Log($"offset: {offset}", 1);
            var matches = 0;
            foreach ((int light, var point) in CORRECT_ORIENTATION) {
                if (point == offset + WirePoint(light)) {
                    matches++;
                    Test.Log($"{light} matches", 1);
                }
            }
            if (matches == CORRECT_ORIENTATION.Count) {
                return offset + WirePoint(id);
            }
            grid = TurnGridRight();
        }
        throw new UnreachableException();
    }

    Point WirePoint(int wireId) => grid.First(it => it.Value == wireId).Key;

    void PrintGrid() {
        var offset = CORRECT_ORIENTATION[1] - WirePoint(1);
        for (var y = 0; y < length; y++) {
            var row = "";
            for (var x = 0; x < length; x++) {
                var point = new Point(x, y);
                int id = grid[point];
                row += $"{id} {offset + point}\t";
            }
            Test.Log(row);
        }
        Test.Log();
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
