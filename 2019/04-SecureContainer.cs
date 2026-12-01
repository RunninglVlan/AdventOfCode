#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2019/day/4
Test.Run((input, part, expected) => {
    int[] range = [.. input.Split('-').Select(int.Parse)];
    var count = 0;
    for (int number = range.First(); number <= range.Last(); number++) {
        if (IsValid(number.ToString(), part == 2)) {
            count++;
        }
    }
    Assert.ActualEqualsExpected(count, expected);
});
return;

bool IsValid(string password, bool checkTriple) {
    var hasDouble = false;
    var previous = '\0';
    var matchingLength = 0;
    foreach (char current in password) {
        if (previous == current) {
            hasDouble = true;
            matchingLength++;
        } else {
            if (checkTriple && matchingLength == 3) {
                return false;
            }
            matchingLength = 1;
        }
        bool increases = previous <= current;
        if (!increases) {
            return false;
        }
        previous = current;
    }
    return (!checkTriple || matchingLength != 3) && hasDouble;
}
