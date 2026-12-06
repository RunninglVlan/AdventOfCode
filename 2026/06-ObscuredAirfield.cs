#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2026/day/6
Test.Run((input, part, expected) => {
    // 1: complete wire connections
    Dictionary<int, HashSet<int>> wireConnections = [];
    foreach (string wireData in input.Split(Environment.NewLine)) {
        string[] data = wireData.Split('-');
        int sourceId = int.Parse(data.First());
        var connections = data.Last().Split(',').Select(int.Parse);
        if (!wireConnections.TryGetValue(sourceId, out var sourceConnections)) {
            wireConnections[sourceId] = sourceConnections = [];
        }
        foreach (int targetId in connections) {
            sourceConnections.Add(targetId);
            if (!wireConnections.TryGetValue(targetId, out var targetConnections)) {
                wireConnections[targetId] = targetConnections = [];
            }
            targetConnections.Add(sourceId);
        }
    }
    // repeat 2-3 until one wire remains
    while (wireConnections.Count > 1) {
        // 2: remove edges - wires with 3 connections
        List<int> removed = [];
        HashSet<int> removedConnections = [];
        foreach ((int id, var connections) in wireConnections.Where(it => it.Value.Count is 2 or 3)) {
            wireConnections.Remove(id);
            removed.Add(id);
            removedConnections.UnionWith(connections);
        }
        // 3: update their connections - remove edges from their connections
        foreach (int removedConnection in removedConnections.Except(removed)) {
            foreach (int id in removed) {
                wireConnections[removedConnection].Remove(id);
            }
        }
    }
    Assert.ActualEqualsExpected(wireConnections.First().Key, expected);
});
