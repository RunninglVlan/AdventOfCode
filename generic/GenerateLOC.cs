// Initially generated with the help of Claude AI.
//
// Writes a README.md into every Advent of Code year folder, with a calendar-like
// Markdown table of the solution LOC of every day.
// LOC excludes blank lines and lines whose first non-whitespace characters are //.
//
// Usage:
//   dotnet run GenerateLOC.cs  -> processes all year folders (see the root path below)

using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;

const string root = "../";

// A year folder is named like "2025".
var yearFolder = new Regex(@"^\d{4}$");
// A solution file is named like "01-SomeName.cs".
var solutionFile = new Regex(@"^(?<day>\d{2})-.*\.cs$");

var yearCount = 0;
foreach (string folder in Directory.GetDirectories(root).Order()) {
    string name = Path.GetFileName(folder);
    if (!yearFolder.IsMatch(name)) {
        continue;
    }
    yearCount++;
    GenerateReadme(folder, int.Parse(name));
}

if (yearCount == 0) {
    throw new InvalidOperationException($"No year folders found in {Path.GetFullPath(root)}");
}
return;

void GenerateReadme(string folder, int year) {
    // Events have 25 days up to 2024, and 12 days since 2025.
    int dayCount = year >= 2025 ? 12 : 25;
    // 12 days make a 4x3 grid, 25 days make a 5x5 grid.
    int daysPerRow = dayCount == 12 ? 4 : 5;

    var locByDay = new SortedDictionary<int, int>();
    foreach (string path in Directory.GetFiles(folder, "*.cs")) {
        var match = solutionFile.Match(Path.GetFileName(path));
        if (!match.Success) {
            continue;
        }
        int day = int.Parse(match.Groups["day"].Value);
        if (day < 1 || day > dayCount) {
            throw new InvalidOperationException($"Day {day} is out of range, {year} has {dayCount} days.");
        }
        if (!locByDay.TryAdd(day, CountLinesOfCode(path))) {
            throw new InvalidOperationException($"Found more than one solution file for day {day} of {year}.");
        }
    }

    // Leave the README alone if there is nothing to put in it.
    if (locByDay.Count == 0) {
        Console.Error.WriteLine($"Warning: skipping {year}, no solution files found.");
        return;
    }

    var orderedLocs = locByDay.Values.OrderBy(loc => loc).ToList();
    var table = new StringBuilder();

    table.AppendLine("### Lines of code");
    table.AppendLine();
    string[] rows = Enumerable.Range(1, dayCount)
            .Chunk(daysPerRow)
            .Select(rowDays => rowDays
                    .Select(day => CellFor(day, locByDay, orderedLocs))
                    .Concat(Enumerable.Repeat("", daysPerRow - rowDays.Length)))
            .Select(cells => $"| {string.Join(" | ", cells)} |")
            .ToArray();
    // Markdown requires a header row, so the first row of days serves as one.
    table.AppendLine(rows[0]);
    table.AppendLine($"|{string.Concat(Enumerable.Repeat(":---:|", daysPerRow))}");
    foreach (string row in rows.Skip(1)) {
        table.AppendLine(row);
    }

    table.AppendLine();
    table.AppendLine($"**Total:** {locByDay.Values.Sum()} LOC · **Days:** {locByDay.Count}/{dayCount}");
    table.AppendLine();
    table.AppendLine("🟢 lowest · 🟡 · 🟠 · 🔴 highest (colors show relative rank across days)");

    File.WriteAllText(Path.Combine(folder, "README.md"), table.ToString());
    Console.WriteLine($"{year}: wrote README.md ({locByDay.Count}/{dayCount} days)");
}

// The day number on top and its LOC below; days without a solution get a dash.
static string CellFor(int day, SortedDictionary<int, int> locByDay, List<int> orderedLocs) {
    string value = locByDay.TryGetValue(day, out int loc)
            ? $"{MarkerFor(loc, orderedLocs)} {loc}".Trim()
            : "—";
    return $"**Day {day}**<br>{value}";
}

static int CountLinesOfCode(string path) =>
        File.ReadLines(path)
                .Count(line => !string.IsNullOrWhiteSpace(line) && !line.TrimStart().StartsWith("//"));

// Marks a value against the other values it should be judged against.
// 🟢 lowest, 🔴 highest, 🟡 and 🟠 in between (no marker if there is nothing to compare with).
[SuppressMessage("ReSharper", "ConvertIfStatementToReturnStatement")]
static string MarkerFor<T>(T value, List<T> orderedValues) where T : IComparable<T> {
    var distinctValues = orderedValues.Distinct().ToList();
    if (distinctValues.Count < 2) {
        return "";
    }
    string[] markers = ["🟢", "🟡", "🟠", "🔴"];
    int rank = distinctValues.FindIndex(it => value.CompareTo(it) == 0);
    var markerIndex = (int)Math.Round((double)rank * (markers.Length - 1) / (distinctValues.Count - 1));
    return markers[markerIndex];
}
