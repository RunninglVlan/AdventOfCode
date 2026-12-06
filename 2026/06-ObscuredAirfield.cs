#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

Test.LogEnabled = false;
// https://adventofcode.com/2026/day/6
Test.Run((input, part, expected) => {
    var wires = new Wires();
    wires.Read(input);
    object result = part == 1 ? wires.MiddleId() : wires.Coordinates(2026);
    Assert.ActualEqualsExpected(result, expected);
});

class Wires {
    readonly Dictionary<Point, int> grid = [];
    int length = -1;

    public void Read(string wires) {
        var wireConnections = WireConnections(wires);
        HashSet<int> visited = [];
        var point = Point.ZERO;
        Point[] directions = [Screen.RIGHT, Screen.DOWN, Screen.LEFT, Screen.UP];
        int directionIndex;
        while (wireConnections.Count > 1) {
            visited.Clear();
            directionIndex = 0;
            var corners = wireConnections.Where(IsCorner).Select(it => it.Key).ToList();
            int corner = corners.First();
            AddWire(corner);
            int current = wireConnections[corner].First();
            AddWire(current);
            int previous = corner;
            while (corners.Count > 0) {
                foreach (int next in wireConnections[current]) {
                    var nextConnections = wireConnections[next];
                    if (next == previous) {
                        continue;
                    }
                    if (nextConnections.Count == 2) {
                        corners.Remove(next);
                        Test.Log($"corners: {corners.Count}");
                        previous = current;
                        current = next;
                        directionIndex++;
                        AddWire(current);
                        if (length < 0) {
                            length = grid.Count;
                        }
                        break;
                    }
                    if (nextConnections.Count == 3) {
                        previous = current;
                        current = next;
                        AddWire(current);
                        break;
                    }
                }
            }
            HashSet<int> cutConnections = [];
            foreach (int id in visited) {
                var connections = wireConnections[id];
                wireConnections.Remove(id);
                cutConnections.UnionWith(connections);
            }
            foreach (int cutConnection in cutConnections) {
                if (!wireConnections.TryGetValue(cutConnection, out var connections)) {
                    continue;
                }
                connections.ExceptWith(visited);
            }
            point = new Point(point.X + 1, point.Y + 1);
        }
        int key = wireConnections.First().Key;
        grid[point] = key;
        Test.Log($"added wire {key} at {point}");
        return;

        void AddWire(int id) {
            if (!grid.TryAdd(point, id)) {
                return;
            }
            Test.Log($"added wire {id} at {point}");
            point += directions[directionIndex];
            visited.Add(id);
        }
    }

    static Dictionary<int, HashSet<int>> WireConnections(string wires) {
        Dictionary<int, HashSet<int>> wireConnections = [];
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
        return wireConnections;

        HashSet<int> Connections(int id) {
            if (!wireConnections.TryGetValue(id, out var connections)) {
                wireConnections[id] = connections = [];
            }
            return connections;
        }
    }

    public object MiddleId() {
        return grid[new Point(length / 2, length / 2)];
    }

    static bool IsCorner(KeyValuePair<int, HashSet<int>> wire) => wire.Value.Count == 2;

    public object Coordinates(int id) {
        return Point.ZERO;
    }
}
