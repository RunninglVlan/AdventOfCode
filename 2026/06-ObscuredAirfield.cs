#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2026/day/6
Test.Run((input, part, expected) => {
    var wires = new Wires();
    wires.Read(input);
    object result = part == 1 ? wires.MiddleId() : wires.Coordinates(2026);
    Assert.ActualEqualsExpected(result, expected);
});

class Wires {
    readonly Dictionary<int, HashSet<int>> wireConnections = [];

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
        return;

        HashSet<int> Connections(int id) {
            if (!wireConnections.TryGetValue(id, out var connections)) {
                wireConnections[id] = connections = [];
            }
            return connections;
        }
    }

    public object MiddleId() {
        while (wireConnections.Count > 1) {
            CutEdges();
        }
        return wireConnections.First().Key;
    }

    void CutEdges() {
        List<int> cut = [];
        HashSet<int> cutConnections = [];
        foreach ((int id, var connections) in wireConnections.Where(IsEdge)) {
            wireConnections.Remove(id);
            cut.Add(id);
            cutConnections.UnionWith(connections);
        }
        foreach (int cutConnection in cutConnections) {
            if (!wireConnections.TryGetValue(cutConnection, out var connections)) {
                continue;
            }
            connections.ExceptWith(cut);
        }
        return;

        bool IsEdge(KeyValuePair<int, HashSet<int>> wire) => wire.Value.Count is 2 or 3;
    }

    public object Coordinates(int id) {
        return Point.ZERO;
    }
}
