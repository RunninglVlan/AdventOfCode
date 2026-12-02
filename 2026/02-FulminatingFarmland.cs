#!/usr/bin/env dotnet
#:include ../generic/Test.cs

Test.LogEnabled = false;
Test.StepEnabled = false;
// https://adventofcode.com/2026/day/2
Test.Run((program, part, expected) => {
    const string waypoints = "roygbv";
    var current = 0;
    var distance = 0;
    foreach (char color in program) {
        int next = waypoints.IndexOf(color);
        if (next > current) {
            Test.Log($"{color} is in front", 1);
            distance += next - current;
        } else if (next == current) {
            Test.Log($"{color} at the same position", 1);
            distance += waypoints.Length;
        } else {
            Test.Log($"{color} is behind", 1);
            distance += waypoints.Length + next - current;
        }
        Test.Log(("current", current, "distance", distance, "next", next));
        current = next;
        Test.Step();
    }
    Assert.ActualEqualsExpected(distance, expected);
});
