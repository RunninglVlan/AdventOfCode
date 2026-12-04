#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;

Test.LogEnabled = false;
Test.Until = "One";
// https://adventofcode.com/2026/day/4
Test.Run((input, part, expected) => {
    string[] barcodes = input.Split(Environment.NewLine);
    int instructions = barcodes.Sum(it => new Barcode(it).Reprint());
    Assert.ActualEqualsExpected(instructions, expected);
});

readonly struct Barcode(string colors) {
    const char ANY_COLOR = '?';

    readonly int uniqueColors = colors.Where(it => it != ANY_COLOR).GroupBy(it => it).Count();

    public int Reprint() {
        Test.Log(colors);
        if (uniqueColors <= 1) {
            Test.Log(1, 1);
            return 1;
        }
        for (var start = 0; start < colors.Length; start++) {
            char color = colors[start];
            if (color == ANY_COLOR) {
                continue;
            }
            for (int instructions = uniqueColors;; instructions++) {
                if (ValidateGroup(start, instructions)) {
                    Test.Log(instructions, 1);
                    return instructions;
                }
            }
        }
        throw new UnreachableException();
    }

    bool ValidateGroup(int start, int count) {
        int end = start + count;
        int current = start;
        for (int i = end; i < colors.Length; i++) {
            char color = colors[i];
            char groupColor = colors[current];
            if (color != groupColor && color != ANY_COLOR && groupColor != ANY_COLOR) {
                return false;
            }
            int next = current + 1;
            current = next < end ? next : start;
        }
        return true;
    }
}
