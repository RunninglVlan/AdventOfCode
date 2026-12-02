#!/usr/bin/env dotnet
#:include ../generic/Test.cs

const string waypoints = "roygbv";
const string waypointsByDistance = "rvbgyo";
// https://adventofcode.com/2026/day/2
Test.Run((program, part, expected) => {
    if (part == 2) {
        program = SortByDistance(program);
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
return;

string SortByDistance(string program) {
    var frequencies = program.CountBy(it => it).ToDictionary(it => it.Key, it => it.Value);
    program = waypointsByDistance.Aggregate(string.Empty, (result, color) => {
        int count = frequencies.GetValueOrDefault(color, 0);
        return result + new string(color, count);
    });
    return program;
}
