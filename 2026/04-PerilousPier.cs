#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2026/day/4
Test.Run((input, part, expected) => {
    string[] barcodes = input.Split(Environment.NewLine);
    int instructions = barcodes.Sum(it => new Barcode(it).Reprint());
    Assert.ActualEqualsExpected(instructions, expected);
});

readonly struct Barcode(string colors) {
    const char ANY_COLOR = '?';

    public int Reprint() {
        Test.Log(colors);
        for (var start = 0; start < colors.Length; start++) {
            char color = colors[start];
            if (color == ANY_COLOR) {
                continue;
            }
            int end = FindEnd(start);
            Test.Log(end - start, 1);
            if (Validate(start, end)) {
                return end - start;
            }
        }
        // if all colors are any, return 1
        return 1;
    }

    int FindEnd(int start) {
        for (int end = start + 1; end < colors.Length; end++) {
            char color = colors[end];
            if (color == ANY_COLOR || color == colors[start]) {
                return end;
            }
        }
        return colors.Length;
    }

    bool Validate(int start, int end) {
        // here i need to validate that it's correct group
        // by repeating the group till the end
        int current = start;
        for (int i = end; i < colors.Length; i++) {
            if (colors[i] != colors[current]) {
                return false;
            }
            int next = current + 1;
            current = next < end ? next : start;
        }
        return true;
    }
}
