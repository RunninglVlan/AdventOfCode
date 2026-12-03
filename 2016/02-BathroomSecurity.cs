#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2016/day/2
Test.Run((input, part, expected) => {
    string[] directions = input.Split(Environment.NewLine);
    var keypad = Keypad.With9Buttons();
    string code = keypad.Code(directions);
    Assert.ActualEqualsExpected(code, expected);
});

class Keypad {
    readonly Dictionary<Point, int> buttons = [];

    public static Keypad With9Buttons() {
        const int side = 3;
        var keypad = new Keypad();
        for (var y = 0; y < side; y++) {
            for (var x = 0; x < side; x++) {
                keypad.buttons[new Point(x, y)] = y * side + x + 1;
            }
        }
        return keypad;
    }

    public string Code(string[] directions) {
        var current = buttons.First(it => it.Value == 5).Key;
        var codeDigits = directions.Select(it => CodeDigit(ref current, it));
        return string.Join("", codeDigits);
    }

    int CodeDigit(ref Point current, string directions) {
        foreach (char direction in directions) {
            var next = current + Screen.ParseDirection(direction, false);
            if (buttons.ContainsKey(next)) {
                current = next;
            }
        }
        return buttons[current];
    }
}
