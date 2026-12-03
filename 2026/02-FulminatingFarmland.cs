#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2026/day/2
Test.Run((input, part, expected) => {
    const string waypoints = "roygbv";
    const string waypointsByDistance = "rvbgyo";
    var program = input.AsEnumerable();
    if (part == 2) {
        program = program.OrderBy(waypointsByDistance.IndexOf);
    }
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
