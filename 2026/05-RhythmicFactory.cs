#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics.CodeAnalysis;

// https://adventofcode.com/2026/day/5
Test.Run((input, part, expected) => {
    string[] buttons = input.Split(' ');
    HashSet<string> numbers = [];
    foreach (string button1 in buttons) {
        foreach (string button2 in buttons) {
            foreach (string button3 in buttons) {
                var number = "";
                number = Press(button1, number);
                number = Press(button2, number);
                number = Press(button3, number);
                numbers.Add(number);
            }
        }
    }
    int sum = numbers.Where(it => !string.IsNullOrEmpty(it)).Select(int.Parse).Sum();
    Assert.ActualEqualsExpected(sum, expected);
});
return;

[SuppressMessage("ReSharper", "InvertIf")]
string Press(string button, string current) {
    if (button == "[bksp]") {
        if (string.IsNullOrEmpty(current)) {
            return current;
        }
        return current[..^1];
    }
    if (button == "[oct]") {
        if (string.IsNullOrEmpty(current)) {
            return current;
        }
        int value = int.Parse(current);
        return Convert.ToString(value, 8);
    }
    if (button.Contains("->")) {
        char from = button[1], to = button[^2];
        return current.Replace(from, to);
    }
    if (button.Contains('/')) {
        if (string.IsNullOrEmpty(current)) {
            return current;
        }
        int value = int.Parse(current);
        int buttonValue = int.Parse(button[2..3]);
        return (value / buttonValue).ToString();
    }
    if (button.Contains('*')) {
        if (string.IsNullOrEmpty(current)) {
            return current;
        }
        int value = int.Parse(current);
        int buttonValue = int.Parse(button[2..3]);
        return (value * buttonValue).ToString();
    }
    return current + button[1..2];
}
