#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/StringExtensions.cs

// https://adventofcode.com/2026/day/8
Test.Run((input, part, expected) => {
    (string seed, int passwordStart, int passwordLength) = Parse(input);
    var value = seed.ToList();
    if (part == 1) {
        Extend(value, passwordStart + passwordLength);
    } else {
        const long offset = 100_000_000_000_000;
        long start = passwordStart + offset;
        // password is contained in some reversed block of the string
        (int sourceStart, long reversedStart) = FindBlock(value.Count, start);
        // extend string to that block
        int sourceEnd = sourceStart * 2 + 1;
        Extend(value, sourceEnd);
        // then reverse it to get to password
        value = value[sourceStart..sourceEnd];
        value.Reverse();
        passwordStart = (int)(start - reversedStart);
    }
    var password = value.GetRange(passwordStart, passwordLength);
    Assert.ActualEqualsExpected(string.Concat(password), expected);
});
return;

(string seed, int passwordStart, int passwordEnd) Parse(string input) {
    string[] data = input.Split(Environment.NewLine);
    string seed = data[0].Split(' ').Last();
    int start = data[1].Split(' ').Last().ToInt() - 1;
    int length = data[2].Split(' ').Last().ToInt();
    return (seed, start, length);
}

void Extend(List<char> value, int max) {
    for (var start = 0; value.Count < max; start++) {
        var source = value.GetRange(start, start + 1);
        source.Reverse();
        value.AddRange(source);
    }
}

(int i, long blockStart) FindBlock(long length, long required) {
    var i = 0;
    long blockStart = 0;
    for (; required > blockStart + i; i++) {
        length += i + 1;
        blockStart = length;
    }
    return (i, blockStart);
}
