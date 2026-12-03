#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Geometry.cs

// https://adventofcode.com/2016/day/2
Test.Run((input, part, expected) => {
    string[] directions = input.Split(Environment.NewLine);
    var keypad = part == 1 ? Keypad.With9Buttons() : Keypad.With13Buttons();
    string code = keypad.Code(directions);
    Assert.ActualEqualsExpected(code, expected);
});

class Keypad(string buttonValues) {
    readonly Dictionary<Point, int> buttonIndices = [];

    public static Keypad With9Buttons() {
        const int side = 3;
        var keypad = new Keypad("123456789");
        for (var y = 0; y < side; y++) {
            for (var x = 0; x < side; x++) {
                keypad.buttonIndices[new Point(x, y)] = y * side + x;
            }
        }
        return keypad;
    }

    public static Keypad With13Buttons() {
        var keypad = new Keypad("123456789ABCD");
        var index = 0;
        keypad.buttonIndices[new Point(0, 0)] = index++;
        keypad.buttonIndices[new Point(-1, 1)] = index++;
        keypad.buttonIndices[new Point(0, 1)] = index++;
        keypad.buttonIndices[new Point(1, 1)] = index++;
        keypad.buttonIndices[new Point(-2, 2)] = index++;
        keypad.buttonIndices[new Point(-1, 2)] = index++;
        keypad.buttonIndices[new Point(0, 2)] = index++;
        keypad.buttonIndices[new Point(1, 2)] = index++;
        keypad.buttonIndices[new Point(2, 2)] = index++;
        keypad.buttonIndices[new Point(-1, 3)] = index++;
        keypad.buttonIndices[new Point(0, 3)] = index++;
        keypad.buttonIndices[new Point(1, 3)] = index++;
        keypad.buttonIndices[new Point(0, 4)] = index;
        return keypad;
    }

    public string Code(string[] directions) {
        int currentIndex = buttonValues.IndexOf('5');
        var current = buttonIndices.First(it => it.Value == currentIndex).Key;
        var codeDigits = directions.Select(it => CodeDigit(ref current, it));
        return string.Join("", codeDigits);
    }

    char CodeDigit(ref Point current, string directions) {
        foreach (char direction in directions) {
            var next = current + Screen.ParseDirection(direction, false);
            if (buttonIndices.ContainsKey(next)) {
                current = next;
            }
        }
        int index = buttonIndices[current];
        return buttonValues[index];
    }
}
