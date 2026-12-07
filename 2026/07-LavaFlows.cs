#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2026/day/7
Test.Run((input, part, expected) => {
    var instructions = input.Split(Environment.NewLine).Select(it => it.Split(' ')).ToList();
    Dictionary<string, Point> known = [];
    Point shovelPosition;
    while (!known.TryGetValue("SHOVEL", out shovelPosition)) {
        for (int i = instructions.Count - 1; i >= 0; i--) {
            string[] instruction = instructions[i];
            string id = instruction[0];
            switch (instruction) {
                case [.., "at", var point]:
                    known[id] = Point.Parse(point);
                    break;
                case [.., var point, "from", var id1]:
                    if (known.TryGetValue(id1, out var knownPoint)) {
                        known[id] = knownPoint + Point.Parse(point);
                    }
                    break;
                case [.., "between", var id1, "and", var id2]:
                    if (known.TryGetValue(id1, out var point1) && known.TryGetValue(id2, out var point2)) {
                        known[id] = (point1 + point2) / 2;
                    }
                    break;
            }
        }
    }
    Assert.ActualEqualsExpected(shovelPosition, expected);
});
