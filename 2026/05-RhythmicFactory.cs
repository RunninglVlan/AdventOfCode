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
                var number = "0";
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

string Press(string button, string number) {
    if (button.Length != 3) {
        if (button == "[bksp]") {
            number = number[..^1];
            return !string.IsNullOrEmpty(number) ? number : "0";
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
    }
    if (number == "0") {
        number = "";
    }
    return number + button[1..2];
}
