#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2019/day/1
Test.Run((input, part, expected) => {
    var masses = input.Split(Environment.NewLine).Select(int.Parse);
    int fuel = masses.Select(it => Fuel(it, part == 2)).Sum();
    Assert.ActualEqualsExpected(fuel, expected);
});
return;

int Fuel(int mass, bool recurse = true) {
    int fuel = mass / 3 - 2;
    if (fuel < 0 || !recurse) {
        return int.Max(fuel, 0);
    }
    return fuel + Fuel(fuel);
}
