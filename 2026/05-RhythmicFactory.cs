#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

// https://adventofcode.com/2026/day/5
Test.Run((input, part, expected) => {
    string[] buttons = input.Split(' ');
    Microwave.Init(buttons);
    Microwave.PressButtons(Microwave.EMPTY, part == 1 ? 3 : null);
    int sum = Microwave.Numbers.Sum();
    Assert.ActualEqualsExpected(sum, expected);
});

static class Microwave {
    public const string EMPTY = "0";

    static string[] Buttons { get; set; } = null!;
    static HashSet<(string value, int? depth)> numbers = null!;
    public static IEnumerable<int> Numbers => numbers.Select(it => int.Parse(it.value)).Distinct();

    public static void Init(string[] buttons) {
        Buttons = buttons;
        numbers = [];
    }

    public static void PressButtons(string current, int? remaining) {
        if (remaining < 0 || current.Length > 4) {
            return;
        }
        if (!numbers.Add((current, remaining))) {
            return;
        }
        foreach (string button in Buttons) {
            string next = Press(button, current);
            PressButtons(next, remaining - 1);
        }
    }

    [SuppressMessage("ReSharper", "ConvertIfStatementToReturnStatement")]
    static string Press(string button, string number) {
        if (button.Length == 3) {
            return (number == EMPTY ? "" : number) + button[1..2];
        }
        if (button == "[bksp]") {
            return number.Length > 1 ? number[..^1] : EMPTY;
        }
        if (button.Contains("->")) {
            char from = button[1], to = button[^2];
            return number.Replace(from, to);
        }
        int value = int.Parse(number);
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
