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
            var before = (values.Count, known.Count);
            for (int i = values.Count - 1; i >= 0; i--) {
                if (TryProcess(i)) {
                    values.RemoveAt(i);
                }
            }
            if ((values.Count, known.Count) == before) {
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
            TrySolve(between, between.Id);
        } else if (known.TryGetValue(between.Id1, out point1)) {
            if (SharesPoint(i, between.Id, between.Id2, out string id)) {
                known[id] = point1;
                return true;
            }
            TrySolve(between, between.Id1);
        } else if (known.TryGetValue(between.Id2, out point2)) {
            if (SharesPoint(i, between.Id, between.Id1, out string id)) {
                known[id] = point2;
                return true;
            }
            TrySolve(between, between.Id2);
        }
        return false;
    }

    void TrySolve(Between between, string id) {
        var matrix = BuildMatrix(between, id, 7, out var ids, out var instructions);
        //Test.Log("original");
        //Test.Log(string.Join(Environment.NewLine, instructions));
        //Test.Log(string.Join(", ", ids));
        //LogMatrix(matrix, ids.Count, instructions.Count);
        SolveMatrix(matrix, ids.Count, instructions.Count);
        //Test.Log("solved");
        //LogMatrix(matrix, ids.Count, instructions.Count);
        for (var y = 0; y < instructions.Count; y++) {
            int found = -1;
            for (var x = 0; x < ids.Count - 1; x++) {
                if (matrix[x, y] == default) {
                    continue;
                }
                if (found < 0) {
                    found = x;
                } else {
                    found = -1;
                    break;
                }
            }
            if (found > 0) {
                string foundId = ids[found];
                var foundPoint = matrix[found, y];
                //Test.Log($"found {foundId} at {foundPoint}");
                known[foundId] = matrix[ids.Count - 1, y] / foundPoint;
            }
        }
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

    Point[,] BuildMatrix(Between main, string knownId, int max, out List<string> ids,
            out List<Instruction> instructions) {
        ids = [.. main.Ids];
        instructions = [main];
        Queue<Instruction> queue = [];
        queue.Enqueue(main);
        while (queue.TryDequeue(out var current) && instructions.Count < max) {
            foreach (string currentId in current.Ids) {
                foreach (var next in values) {
                    if (!next.Ids.Contains(currentId) || instructions.Contains(next)) {
                        continue;
                    }
                    foreach (string nextId in next.Ids) {
                        if (ids.Contains(nextId)) {
                            continue;
                        }
                        ids.Add(nextId);
                    }
                    instructions.Add(next);
                    queue.Enqueue(next);
                }
            }
        }
        ids.Remove(knownId);
        ids.Add(knownId);
        var matrix = new Point[ids.Count, instructions.Count];
        for (var y = 0; y < instructions.Count; y++) {
            switch (instructions[y]) {
                case From from: {
                    int x = ids.IndexOf(from.Id);
                    matrix[x, y] = Point.ONE;
                    x = ids.IndexOf(from.Id1);
                    matrix[x, y] = Point.ONE * -1;
                    x = ids.Count - 1;
                    matrix[x, y] = from.Offset;
                    break;
                }
                case Between between when !between.Ids.Contains(knownId): {
                    int x = ids.IndexOf(between.Id);
                    matrix[x, y] = Point.ONE * 2;
                    x = ids.IndexOf(between.Id1);
                    matrix[x, y] = Point.ONE * -1;
                    x = ids.IndexOf(between.Id2);
                    matrix[x, y] = Point.ONE * -1;
                    break;
                }
                case Between between when between.Id == knownId: {
                    int x = ids.IndexOf(between.Id1);
                    matrix[x, y] = Point.ONE;
                    x = ids.IndexOf(between.Id2);
                    matrix[x, y] = Point.ONE;
                    x = ids.Count - 1;
                    matrix[x, y] = known[between.Id] * 2;
                    break;
                }
                case Between between when between.Id1 == knownId: {
                    int x = ids.IndexOf(between.Id);
                    matrix[x, y] = Point.ONE * 2;
                    x = ids.IndexOf(between.Id2);
                    matrix[x, y] = Point.ONE * -1;
                    x = ids.Count - 1;
                    matrix[x, y] = known[between.Id1];
                    break;
                }
                case Between between when between.Id2 == knownId: {
                    int x = ids.IndexOf(between.Id);
                    matrix[x, y] = Point.ONE * 2;
                    x = ids.IndexOf(between.Id1);
                    matrix[x, y] = Point.ONE * -1;
                    x = ids.Count - 1;
                    matrix[x, y] = known[between.Id2];
                    break;
                }
            }
        }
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
