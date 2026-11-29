#!/usr/bin/env dotnet
#:include ../generic/Test.cs

using System.Diagnostics.CodeAnalysis;

// https://adventofcode.com/2017/day/4
Test.Run((notes, part, expected) => {
    string[] passphrases = notes.Split(Environment.NewLine);
    int validPassphrases = passphrases.Sum(it => IsValid(it, part == 2) ? 1 : 0);
    Assert.ActualEqualsExpected(validPassphrases, expected);
});
return;

[SuppressMessage("ReSharper", "SuggestVarOrType_BuiltInTypes")]
bool IsValid(string passphrase, bool useAnagrams) {
    var words = passphrase.Split(' ')
            .Select(word => useAnagrams ? new string(word.OrderBy(it => it).ToArray()) : word)
            .ToArray();
    HashSet<string> unique = [.. words];
    return words.Length == unique.Count;
}
