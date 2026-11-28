#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2015/day/2
Test.Run((notes, part, expected) => {
    var dimensions = notes.Split(Environment.NewLine).Select(Dimensions.From);
    int result = part switch {
        1 => dimensions.Sum(it => it.WrappingPaper()),
        _ => dimensions.Sum(it => it.Ribbon()),
    };
    Assert.ActualEqualsExpected(result, expected);
});

readonly record struct Dimensions(int Length, int Width, int Height) {
    public static Dimensions From(string dimensions) {
        int[] data = [.. dimensions.Split('x').Select(int.Parse)];
        return new Dimensions(data[0], data[1], data[2]);
    }

    public int WrappingPaper() {
        int[] sideAreas = [Length * Width, Width * Height, Height * Length];
        int surfaceArea = sideAreas.Select(it => it * 2).Sum();
        return surfaceArea + sideAreas.Min();
    }

    public int Ribbon() {
        int[] sidePerimeters = [2 * Length + 2 * Width, 2 * Width + 2 * Height, 2 * Height + 2 * Length];
        int surfaceVolume = Length * Width * Height;
        return sidePerimeters.Min() + surfaceVolume;
    }
}
