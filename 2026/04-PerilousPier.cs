#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;

// Test.From = "Additional Example 11";
Test.LogEnabled = false;
Test.StepEnabled = false;
// https://adventofcode.com/2026/day/4
Test.Run((input, part, expected) => {
    string[] barcodes = input.Split(Environment.NewLine);
    int instructions = barcodes.Sum(it => {
        int count = new Barcode(it).Reprint();
        Test.Step();
        return count;
    });
    Assert.ActualEqualsExpected(instructions, expected);
});

readonly struct Barcode(string colors) {
    const char ANY_COLOR = '?';

    readonly int uniqueColors = colors.Where(it => it != ANY_COLOR).GroupBy(it => it).Count();

    public int Reprint() {
        Test.Log($"{colors} - unique: {uniqueColors}");
        if (uniqueColors == 0) {
            Test.Log($"{colors} - 1 ({ANY_COLOR})", color: ConsoleColor.Green);
            return 1;
        }
        for (var start = 0; start < colors.Length; start++) {
            char color = colors[start];
            if (color == ANY_COLOR) {
                continue;
            }
            for (int instructions = uniqueColors;; instructions++) {
                if (ValidateGroup(start, instructions)) {
                    return instructions;
                }
            }
        }
        throw new UnreachableException();
    }

    bool ValidateGroup(int start, int count) {
        int end = start + count;
        char[] group = [.. colors[start..end]];
        var current = 0;
        string log = colors[..end];
        for (int i = end; i < colors.Length; i++) {
            char color = colors[i];
            char groupColor = group[current];
            if (color == groupColor || color == ANY_COLOR || groupColor == ANY_COLOR) {
                if (color != ANY_COLOR && groupColor == ANY_COLOR) {
                    group[current] = color;
                }
                log += groupColor;
            } else {
                Test.Log($"{log} - {count} ({colors[start..end]})");
                return false;
            }
            current = (current + 1) % count;
            // int next = current + 1;
            // current = next < end ? next : start;
        }
        Test.Log($"{log} - {count} ({colors[start..end]})", color: ConsoleColor.Green);
        return true;
    }
}
