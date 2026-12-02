#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2026/day/2
Test.Run((program, part, expected) => {
    const string waypoints = "roygbv";
    var current = 0;
    var distance = 0;
    foreach (char color in program) {
        int next = waypoints.IndexOf(color);
        int nextDistance = (waypoints.Length + next - current) % waypoints.Length;
        distance += nextDistance == 0 ? waypoints.Length : nextDistance;
        current = next;
    }
    Assert.ActualEqualsExpected(distance, expected);
});
