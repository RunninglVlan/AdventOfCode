#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://adventofcode.com/2017/day/4
Test.Run((notes, part, expected) => {
    string[] passphrases = notes.Split(Environment.NewLine);
    int validPassphrases = passphrases.Sum(it => IsValid(it) ? 1 : 0);
    Assert.ActualEqualsExpected(validPassphrases, expected);
});
return;

bool IsValid(string passphrase) {
    string[] words = passphrase.Split(' ');
    HashSet<string> unique = [.. words];
    return words.Length == unique.Count;
}
