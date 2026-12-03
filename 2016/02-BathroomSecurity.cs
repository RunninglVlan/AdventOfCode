#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2016/day/2
Dictionary<char, int> shifts = new() {
    { 'U', -3 },
    { 'D', 3 },
    { 'L', -1 },
    { 'R', 1 }
};
const int min = 1, max = 9;
Test.Run((input, part, expected) => {
    var current = 5;
    var codeDigits = input.Split(Environment.NewLine)
            .Select(directions => CodeDigit(ref current, directions));
    string code = string.Join("", codeDigits);
    Assert.ActualEqualsExpected(code, expected);
});
return;

int CodeDigit(ref int current, string directions) {
    foreach (char direction in directions) {
        int next = current + shifts[direction];
        if (next is >= min and <= max) {
            current = next;
        }
    }
    return current;
}
