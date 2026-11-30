#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2019/day/1
Test.Run((input, part, expected) => {
    var masses = input.Split(Environment.NewLine).Select(int.Parse);
    int fuel = masses.Select(Fuel).Sum();
    Assert.ActualEqualsExpected(fuel, expected);
});
return;

int Fuel(int mass) {
    return mass / 3 - 2;
}
