#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

// https://adventofcode.com/2026/day/5
Test.Run((input, part, expected) => {
    Microwave.Buttons = input.Split(' ');
    HashSet<string> numbers = [];
    Microwave.PressButtons(Microwave.EMPTY, numbers, part);
    int sum = numbers.Sum(int.Parse);
    Assert.ActualEqualsExpected(sum, expected);
});

static class Microwave {
    public const string EMPTY = "0";

    public static string[] Buttons { get; set; } = null!;

    public static void PressButtons(string current, HashSet<string> numbers, int part, int depth = 0) {
        if (depth > 3 && part == 1 || current.Length > 4 && part == 2 || depth > 7) {
            return;
        }
        numbers.Add(current);
        foreach (string button in Buttons) {
            string next = Press(button, current);
            PressButtons(next, numbers, part, depth + 1);
        }
    }

    [SuppressMessage("ReSharper", "ConvertIfStatementToReturnStatement")]
    static string Press(string button, string numbers) {
        if (button.Length == 3) {
            return (numbers == EMPTY ? "" : numbers) + button[1..2];
        }
        if (button == "[bksp]") {
            return numbers.Length > 1 ? numbers[..^1] : EMPTY;
        }
        if (button.Contains("->")) {
            char from = button[1], to = button[^2];
            return numbers.Replace(from, to);
        }
        int value = int.Parse(numbers);
        if (button == "[oct]") {
            return Convert.ToString(value, 8);
        }
        int buttonValue = int.Parse(button[2..3]);
        if (button.Contains('/')) {
            return (value / buttonValue).ToString();
        }
        if (button.Contains('*')) {
            return (value * buttonValue).ToString();
        }
        throw new UnreachableException();
    }
}
