#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;

// https://adventofcode.com/2026/day/4
Test.Run((input, part, expected) => {
    string[] barcodes = input.Split(Environment.NewLine);
    int instructions = part == 1
            ? barcodes.Sum(it => new Barcode(it).Reprint())
            : new Barcode(string.Join("", barcodes)).Reprint();
    Assert.ActualEqualsExpected(instructions, expected);
});

readonly struct Barcode(string colors) {
    const char ANY_COLOR = '?';

    readonly int uniqueColors = colors.Where(it => it != ANY_COLOR).GroupBy(it => it).Count();

    public int Reprint() {
        if (uniqueColors <= 0) {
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
        for (int current = 0, next = end; next < colors.Length; current = (current + 1) % count, next++) {
            char nextColor = colors[next];
            char groupColor = group[current];
            if (nextColor == ANY_COLOR) {
                continue;
            }
            if (groupColor == ANY_COLOR) {
                group[current] = nextColor;
                continue;
            }
            if (nextColor != groupColor) {
                return false;
            }
        }
        return true;
    }
}
