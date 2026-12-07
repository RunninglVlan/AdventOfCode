#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics.CodeAnalysis;

// https://adventofcode.com/2026/day/7
Test.Run((input, part, expected) => {
    var instructions = input.Split(Environment.NewLine).Select(it => it.Split(' ')).ToList();
    Dictionary<string, Point> known = [];
    string search = part == 1 ? "SHOVEL" : "X";
    Point position;
    var counter = 1000;
    while (!known.TryGetValue(search, out position) && --counter > 0) {
        for (int i = instructions.Count - 1; i >= 0; i--) {
            string[] instruction = instructions[i];
            if (TryProcess(instruction, known)) {
                instructions.RemoveAt(i);
            }
        }
    }
    Assert.ActualEqualsExpected(position, expected);
});
return;

[SuppressMessage("ReSharper", "InvertIf")]
bool TryProcess(string[] instruction, Dictionary<string, Point> known) {
    switch (instruction) {
        case [var id, .., "at", var point]:
            known[id] = Point.Parse(point);
            return true;
        case [var id, .., var point, "from", var id1]:
            if (known.TryGetValue(id1, out var knownPoint)) {
                known[id] = knownPoint + Point.Parse(point);
                return true;
            }
            if (known.TryGetValue(id, out knownPoint)) {
                known[id1] = knownPoint - Point.Parse(point);
                return true;
            }
            return false;
        case [var id, .., "between", var id1, "and", var id2]:
            if (!known.TryGetValue(id1, out var point1) || !known.TryGetValue(id2, out var point2)) {
                return false;
            }
            known[id] = (point1 + point2) / 2;
            return true;
    }
    return false;
}
