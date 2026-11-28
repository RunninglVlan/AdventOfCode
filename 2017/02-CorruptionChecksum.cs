#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics;

// https://adventofcode.com/2017/day/2
Test.Run((notes, part, expected) => {
    int[][] rows = [.. notes.Split(Environment.NewLine).Select(it => it.Split("\t").Select(int.Parse).ToArray())];
    int checksum = rows.Sum(it => part == 1 ? it.Max() - it.Min() : DivideEvenlyDivisible(it));
    Assert.ActualEqualsExpected(checksum, expected);
});
return;

int DivideEvenlyDivisible(int[] numbers) {
    for (var i = 0; i < numbers.Length; i++) {
        int numberI = numbers[i];
        for (int j = i + 1; j < numbers.Length; j++) {
            int numberJ = numbers[j];
            (int max, int min) = numberI > numberJ ? (numberI, numberJ) : (numberJ, numberI);
            if (max % min == 0) {
                return max / min;
            }
        }
    }
    throw new UnreachableException();
}
