#!/usr/bin/env dotnet
#:include ../generic/Test.cs

Test.Until = "One";
// https://adventofcode.com/2026/day/6
Test.Run((input, part, expected) => {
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
    var wireWithMostConnections = wireConnections
            .OrderByDescending(it => it.Value.Count)
            .First();
    Assert.ActualEqualsExpected(wireWithMostConnections.Key, expected);
});
