#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

if (false) {
// todo: figure out how to populate matrix to process more instructions
// todo: maybe start with between instructions that have any known point
// todo: and add related instructions up to some max?
// todo: remove debug
// todo: update progress, check solution megathread
/*
[THF, 20187,17273]
THF is between NPP and MBT
BWDND is 71,-80 from NPP
MBT is -71,80 from CFN
WCJFFW is between BWDND and CFN

    P(BWDND) = P(NPP) + 71,-80
P(BWDND) + -71,80 = P(NPP)
    P(MBT) = P(CFN) + -71,80
P(MBT) = P(CFN) + -71,80
    P(WCJFFW) = (P(BWDND) + P(CFN)) / 2
P(WCJFFW) * 2 = (P(BWDND) + P(CFN)) * 2 / 2
P(WCJFFW) * 2 = P(BWDND) + P(CFN)
P(WCJFFW) * 2 - P(CFN) = P(BWDND)
    P(THF) = (P(NPP) + P(MBT)) / 2
20187,17273 = (P(NPP) + P(MBT)) / 2
20187,17273 = (P(BWDND) + -71,80 + P(MBT)) / 2
20187,17273 = (P(BWDND) + -71,80 + P(CFN) + -71,80) / 2
20187,17273 = (P(WCJFFW) * 2 - P(CFN) + -71,80 + P(CFN) + -71,80) / 2
20187,17273 = (P(WCJFFW) * 2 + -71,80 + -71,80) / 2
20187,17273 = (P(WCJFFW) * 2 + -71,80 * 2) / 2
20187,17273 = P(WCJFFW) -71,80
20187,17273 + 71,-80 = P(WCJFFW)
20258,17193 = P(WCJFFW)
 */
/*
4 equations
5 unknowns: BWDND, NPP, MBT, CFN, WCJFFW

     1*BWDND + -1*NPP + 0     +  0     + 0        = 71,-80
     0       +  0     + 1*MBT + -1*CFN + 0        = -71,80
    -1*BWDND +  0     + 0     + -1*CFN + 2*WCJFFW = 0
     0       +  1*NPP + 1*MBT +  0     + 0        = 2*(20187,17273)

     2*WCJFFW = 40516,34386
     WCJFFW = 20258,17193
 */

    var myMatrix = BuildMatrix();
    Test.Log("original");
    LogMatrix(myMatrix, 6, 4);
    SolveMatrix(myMatrix, 6, 4);
    Test.Log("solved");
    LogMatrix(myMatrix, 6, 4);
    return;

    Point[,] BuildMatrix() {
        var matrix = new Point[6, 4];
        int x = 0, y = 0;
        matrix[x++, y] = Point.ONE;
        matrix[x++, y] = Point.ONE * -1;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ZERO;
        matrix[x, y++] = new Point(71, -80);
        x = 0;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ONE;
        matrix[x++, y] = Point.ONE * -1;
        matrix[x++, y] = Point.ZERO;
        matrix[x, y++] = new Point(-71, 80);
        x = 0;
        matrix[x++, y] = Point.ONE * -1;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ONE * -1;
        matrix[x++, y] = Point.ONE * 2;
        matrix[x, y++] = Point.ZERO;
        x = 0;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ONE;
        matrix[x++, y] = Point.ONE;
        matrix[x++, y] = Point.ZERO;
        matrix[x++, y] = Point.ZERO;
        matrix[x, y] = new Point(20187, 17273) * 2;
        return matrix;
    }

    void SolveMatrix(Point[,] matrix, int width, int height) {
        for (int x = 0, y = 0; x < width && y < height; x++, y++) {
            if (matrix[x, y] == Point.ZERO) {
                Swap2Rows(x, y);
            }
            for (int yBelow = y + 1; yBelow < height; yBelow++) {
                if (matrix[x, yBelow] != Point.ZERO) {
                    SubtractMultipleOfRow(x, yBelow);
                }
            }
        }
        return;

        void Swap2Rows(int pivotX, int pivotY) {
            if (!TryFindRow(pivotX, pivotY, +1, out int y)) {
                return;
            }
            for (var x = 0; x < width; x++) {
                (matrix[x, pivotY], matrix[x, y]) = (matrix[x, y], matrix[x, pivotY]);
            }
        }

        void SubtractMultipleOfRow(int pivotX, int cellY) {
            TryFindRow(pivotX, cellY, -1, out int y);
            var multiple = matrix[pivotX, cellY] / matrix[pivotX, y];
            for (var x = 0; x < width; x++) {
                matrix[x, cellY] -= matrix[x, y] * multiple;
            }
        }

        bool TryFindRow(int x, int y, int direction, out int row) {
            row = y + direction;
            while (row < height && matrix[x, row] == Point.ZERO) {
                row += direction;
            }
            return row < height;
        }
    }

    void LogMatrix(Point[,] matrix, int width, int height) {
        for (var y = 0; y < height; y++) {
            var row = "";
            for (var x = 0; x < width; x++) {
                row += matrix[x, y] + "\t";
            }
            Test.Log(row);
        }
    }
}

Test.From = "Two";
// https://adventofcode.com/2026/day/7
Test.Run((input, part, expected) => {
    var instructions = new Instructions();
    instructions.Read(input);
    var point = instructions.Search(part == 1 ? "SHOVEL" : "X");
    Assert.ActualEqualsExpected(point, expected);
});

class Instructions {
    List<Instruction> values = null!;
    readonly Dictionary<string, Point> known = [];

    public void Read(string instructions) {
        values = [.. instructions.Split(Environment.NewLine).Select(Instruction.Parse)];
    }

    public Point Search(string searchId) {
        Test.Log($"searching: {searchId}");
        Point foundPoint;
        int total = values.Count;
        while (!known.TryGetValue(searchId, out foundPoint)) {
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
        return foundPoint;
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

abstract record Instruction(string[] Ids) {
    public static Instruction Parse(string instruction) {
        return instruction.Split(' ') switch {
            [var id, .., "at", var point] => new At(id, Point.Parse(point)),
            [var id, .., var point, "from", var id1] => new From([id, id1], Point.Parse(point)),
            [var id, .., "between", var id1, "and", var id2] => new Between([id, id1, id2]),
            _ => throw new UnreachableException()
        };
    }
}

record At(string Id, Point Point) : Instruction([Id]) {
    public override string ToString() => $"{Id} is at {Point}";
}

record From(string[] Ids, Point Offset) : Instruction(Ids) {
    public string Id => Ids[0];
    public string Id1 => Ids[1];

    public override string ToString() => $"{Id} is {Offset} from {Id1}";
}

record Between(string[] Ids) : Instruction(Ids) {
    public string Id => Ids[0];
    public string Id1 => Ids[1];
    public string Id2 => Ids[2];

    public override string ToString() => $"{Id} is between {Id1} and {Id2}";
}
