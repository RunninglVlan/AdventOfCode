#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2019/day/4
Test.Run((input, part, expected) => {
    int[] range = [.. input.Split('-').Select(int.Parse)];
    var count = 0;
    for (int number = range.First(); number <= range.Last(); number++) {
        if (IsValid(number.ToString())) {
            count++;
        }
    }
    Assert.ActualEqualsExpected(count, expected);
});
return;

bool IsValid(string password) {
    var hasDouble = false;
    for (var i = 0; i < password.Length - 1; i++) {
        char current = password[i];
        char next = password[i + 1];
        if (current == next) {
            hasDouble = true;
        }
        bool doesNotIncrease = current > next;
        if (doesNotIncrease) {
            return false;
        }
    }
    return hasDouble;
}
