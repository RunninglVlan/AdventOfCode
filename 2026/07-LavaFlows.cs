#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

Test.From = "Two";
// https://adventofcode.com/2026/day/7
Test.Run((input, part, expected) => {
    var instructions = new Instructions();
    instructions.Read(input);
    var point = instructions.Search(part == 1 ? "SHOVEL" : "X");
    Assert.ActualEqualsExpected(point, expected);
});

class Instructions {
    List<IInstruction> values = null!;
    readonly Dictionary<string, Point> known = [];

    public void Read(string instructions) {
        values = [.. instructions.Split(Environment.NewLine).Select(IInstruction.Parse)];
    }

    public Point Search(string id) {
        Test.Log($"searching: {id}");
        Point point;
        int total = values.Count;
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
        Test.Log($"processed: {total - values.Count}/{total}");
        foreach (var pair in known) {
            Test.Log(pair);
        }
        Test.Log("any is known");
        for (int i = values.Count - 1; i >= 0; i--) {
            if (values[i] is not Between between) {
                continue;
            }
            if (known.ContainsKey(between.Id) || known.ContainsKey(between.Id1) || known.ContainsKey(between.Id2)) {
                Test.Log($"{values[i]}: any is known");
                values.RemoveAt(i);
            }
        }
        Test.Log($"processed: {total - values.Count}/{total}");
        Test.Log("remaining");
        foreach (var instruction in values) {
            Test.Log($"{instruction}: remaining");
        }
        return point;
    }

    [SuppressMessage("ReSharper", "InvertIf")]
    bool TryProcess(int i) {
        switch (values[i]) {
            case At at:
                known[at.Id] = at.Point;
                return true;
            case From from:
                if (known.TryGetValue(from.Id1, out var knownPoint)) {
                    known[from.Id] = knownPoint + from.Offset;
                    return true;
                }
                if (known.TryGetValue(from.Id, out knownPoint)) {
                    known[from.Id1] = knownPoint - from.Offset;
                    return true;
                }
                return false;
            case Between between:
                return TryProcessBetween(i, between);
        }
        return false;
    }

    [SuppressMessage("ReSharper", "InvertIf")]
    bool TryProcessBetween(int i, Between between) {
        if (known.TryGetValue(between.Id1, out var point1) && known.TryGetValue(between.Id2, out var point2)) {
            known[between.Id] = (point1 + point2) / 2;
            return true;
        }
        if (known.TryGetValue(between.Id, out var point)) {
            if (known.TryGetValue(between.Id1, out point1)) {
                known[between.Id2] = point * 2 - point1;
                return true;
            }
            if (known.TryGetValue(between.Id2, out point2)) {
                known[between.Id1] = point * 2 - point2;
                return true;
            }
            if (SharesPoint(i, between.Id1, between.Id2, out string id)) {
                known[id] = point;
                return true;
            }
        } else if (known.TryGetValue(between.Id1, out point1)) {
            if (SharesPoint(i, between.Id, between.Id2, out string id)) {
                known[id] = point1;
                return true;
            }
        } else if (known.TryGetValue(between.Id2, out point2)) {
            if (SharesPoint(i, between.Id, between.Id1, out string id)) {
                known[id] = point2;
                return true;
            }
        }
        return false;
    }

    /// From instructions
    /// <list type="bullet">
    ///   <item>MQTKJK is between DSBH and GDKP</item>
    ///   <item>MQTKJK is between SJC and GDKP</item>
    ///   <item>VQF is between GWMHFB and GDJD</item>
    ///   <item>VQF is between RGCF and GWMHFB</item>
    /// </list>
    /// follows that DSBH with SJC share a point, and GDJD with RGCF too.
    /// From instructions
    /// <list type="bullet">
    ///   <item>WKTCG is between VDQTK and JBMPJ</item>
    ///   <item>TNBP is between VDQTK and JBMPJ</item>
    ///   <item>GDPVG is between VHGGV and GNPCWS</item>
    ///   <item>BQVQWT is between GNPCWS and VHGGV</item>
    /// </list>
    /// follows that WKTCG with TNBP share a point, and GDPVG with BQVQWT too.
    [SuppressMessage("ReSharper", "InvertIf")]
    bool SharesPoint(int i, string id1, string id2, out string id) {
        id = null!;
        for (var j = 0; j < values.Count; j++) {
            if (j == i || values[j] is not Between between) {
                continue;
            }
            if (between.Id == id1 && between.Id1 == id2) {
                id = between.Id2;
                return true;
            }
            if (between.Id == id1 && between.Id2 == id2) {
                id = between.Id1;
                return true;
            }
            if (between.Id1 == id1 && between.Id2 == id2 || between.Id2 == id1 && between.Id1 == id2) {
                id = between.Id;
                return true;
            }
        }
        return false;
    }
}

interface IInstruction {
    public static IInstruction Parse(string instruction) {
        return instruction.Split(' ') switch {
            [var id, .., "at", var point] => new At(id, Point.Parse(point)),
            [var id, .., var point, "from", var id1] => new From(id, Point.Parse(point), id1),
            [var id, .., "between", var id1, "and", var id2] => new Between(id, id1, id2),
            _ => throw new UnreachableException()
        };
    }
}

readonly record struct At(string Id, Point Point) : IInstruction {
    public override string ToString() => $"{Id} is at {Point}";
}

readonly record struct From(string Id, Point Offset, string Id1) : IInstruction {
    public override string ToString() => $"{Id} is {Offset} from {Id1}";
}

readonly record struct Between(string Id, string Id1, string Id2) : IInstruction {
    public override string ToString() => $"{Id} is between {Id1} and {Id2}";
}
