#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2026/day/5
Test.Run((input, part, expected) => {
    string[] buttons = input.Split(' ');
    HashSet<int> numbers = [];
    foreach (string button1 in buttons) {
        foreach (string button2 in buttons) {
            foreach (string button3 in buttons) {
                var microwave = new Microwave();
                microwave.Press(button1);
                microwave.Press(button2);
                microwave.Press(button3);
                numbers.Add(microwave.Numbers);
            }
        }
    }
    int sum = numbers.Sum();
    Assert.ActualEqualsExpected(sum, expected);
});

class Microwave {
    const string EMPTY = "0";

    string numbers = EMPTY;
    public int Numbers => int.Parse(numbers);

    public void Press(string button) {
        if (button.Length == 3) {
            numbers = (numbers == EMPTY ? "" : numbers) + button[1..2];
            return;
        }
        if (button == "[bksp]") {
            numbers = numbers.Length > 1 ? numbers[..^1] : EMPTY;
            return;
        }
        if (button.Contains("->")) {
            char from = button[1], to = button[^2];
            numbers = numbers.Replace(from, to);
            return;
        }
        int value = int.Parse(numbers);
        if (button == "[oct]") {
            numbers = Convert.ToString(value, 8);
            return;
        }
        int buttonValue = int.Parse(button[2..3]);
        if (button.Contains('/')) {
            numbers = (value / buttonValue).ToString();
            return;
        }
        if (button.Contains('*')) {
            numbers = (value * buttonValue).ToString();
        }
    }
}
