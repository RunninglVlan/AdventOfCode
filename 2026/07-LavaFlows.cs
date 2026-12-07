#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics.CodeAnalysis;

// https://adventofcode.com/2026/day/7
Test.Run((input, part, expected) => {
    var instructions = new Instructions();
    instructions.Read(input);
    var point = instructions.Search(part == 1 ? "SHOVEL" : "X");
    Assert.ActualEqualsExpected(point, expected);
});

class Instructions {
    List<string[]> values = null!;
    readonly Dictionary<string, Point> known = [];

    public void Read(string instructions) {
        values = [.. instructions.Split(Environment.NewLine).Select(it => it.Split(' '))];
    }

    public Point Search(string id) {
        Point point;
        while (!known.TryGetValue(id, out point)) {
            int before = values.Count;
            for (int i = values.Count - 1; i >= 0; i--) {
                if (TryProcess(i)) {
                    values.RemoveAt(i);
                }
            }
            if (values.Count == before) {
                break;
            }
        }
        return point;
    }

    [SuppressMessage("ReSharper", "InvertIf")]
    bool TryProcess(int i) {
        switch (values[i]) {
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
            case var _ when IsBetween(values[i], out string id, out string id1, out string id2):
                if (known.TryGetValue(id1, out var point1) && known.TryGetValue(id2, out var point2)) {
                    known[id] = (point1 + point2) / 2;
                    return true;
                }
                if (known.TryGetValue(id1, out point1)) {
                    if (SamePointExists(i, id, id2, out string samePointId)) {
                        known[samePointId] = point1;
                        return true;
                    }
                } else if (known.TryGetValue(id2, out point2)) {
                    if (SamePointExists(i, id, id1, out string samePointId)) {
                        known[samePointId] = point2;
                        return true;
                    }
                }
                return false;
        }
        return false;
    }

    static bool IsBetween(string[] instruction, out string outId, out string outId1, out string outId2) {
        outId = outId1 = outId2 = null!;
        if (instruction is not [var id, .., "between", var id1, "and", var id2]) {
            return false;
        }
        (outId, outId1, outId2) = (id, id1, id2);
        return true;
    }

    [SuppressMessage("ReSharper", "InvertIf")]
    bool SamePointExists(int i, string idI, string unknownId, out string samePointId) {
        samePointId = null!;
        for (var j = 0; j < values.Count; j++) {
            if (j == i || !IsBetween(values[j], out string id, out string id1, out string id2) || id != idI) {
                continue;
            }
            if (id1 == unknownId) {
                samePointId = id2;
                return true;
            }
            if (id2 == unknownId) {
                samePointId = id1;
                return true;
            }
        }
        return false;
    }
}
