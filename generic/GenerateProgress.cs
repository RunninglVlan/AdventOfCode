// Initially generated with the help of Claude AI.
//
// Writes the progress README.md files of the repository:
//  - the root one, with a summary and a level map of the solved days of every year;
//  - one in every year folder, with a calendar-like HTML table of the solution LOC of every day.
// A day counts as solved if it has a solution file.
// LOC excludes blank lines and lines whose first non-whitespace characters are //.
//
// Usage:
//   dotnet run GenerateProgress.cs  -> processes all year folders (see the root path below)

using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;

const string root = "../";
const int firstYear = 2015;
const int progressBarWidth = 20;
const int levelsPerLine = 13; // 25 days take two lines, 12 days take one

// Everything is scanned before writing, so an invalid solution file leaves all READMEs untouched.
var years = ScanYears();

foreach (var year in years) {
    if (year.SolvedCount > 0) {
        WriteYearReadme(year);
    }
}
WriteRootReadme();
return;

// Every year from the first one to the latest year folder, including the ones without a folder.
List<YearProgress> ScanYears() {
    // A year folder is named like "2025".
    var yearFolder = new Regex(@"^\d{4}$");
    int[] folderYears = Directory.GetDirectories(root)
            .Select(Path.GetFileName)
            .OfType<string>()
            .Where(name => yearFolder.IsMatch(name))
            .Select(int.Parse)
            .Where(year => year >= firstYear)
            .ToArray();

    if (folderYears.Length == 0) {
        throw new InvalidOperationException($"No year folders found in {Path.GetFullPath(root)}");
    }

    return Enumerable.Range(firstYear, folderYears.Max() - firstYear + 1)
            .Select(ScanYear)
            .ToList();
}

YearProgress ScanYear(int year) {
    // A solution file is named like "01-SomeName.cs".
    var solutionFile = new Regex(@"^(?<day>\d{2})-.*\.cs$");
    var progress = new YearProgress(year, []);
    string folder = Path.Combine(root, year.ToString());
    if (!Directory.Exists(folder)) {
        return progress;
    }

    foreach (string path in Directory.GetFiles(folder, "*.cs")) {
        var match = solutionFile.Match(Path.GetFileName(path));
        if (!match.Success) {
            continue;
        }
        int day = int.Parse(match.Groups["day"].Value);
        if (day < 1 || day > progress.DayCount) {
            throw new InvalidOperationException(
                    $"Day {day} is out of range, {year} has {progress.DayCount} days.");
        }
        if (!progress.LocByDay.TryAdd(day, CountLinesOfCode(path))) {
            throw new InvalidOperationException($"Found more than one solution file for day {day} of {year}.");
        }
    }
    return progress;
}

void WriteRootReadme() {
    int solved = years.Sum(year => year.SolvedCount);
    int total = years.Sum(year => year.DayCount);
    int completedYears = years.Count(year => year.IsComplete);
    // Both are rounded down, so they only look full when everything is solved.
    int filled = solved * progressBarWidth / total;
    int percent = solved * 100 / total;
    var readme = new StringBuilder();

    // <br> keeps the lines of the quote apart.
    readme.AppendLine("> 🎄 **Advent of Code**<br>");
    readme.AppendLine(
            $"> **{solved}/{total}** days solved · 🏆 **{completedYears}** {(completedYears == 1 ? "year" : "years")} completed<br>");
    readme.AppendLine(
            $"> `{new string('█', filled)}{new string('░', progressBarWidth - filled)}` {percent}%");
    readme.AppendLine();
    readme.AppendLine("| Year | Progress | Days | 🏆 |");
    readme.AppendLine("|---|---|---:|:---:|");

    foreach (var year in Enumerable.Reverse(years)) {
        // Only years with solutions have a README worth linking to.
        string yearCell = year.SolvedCount > 0 ? $"[{year.Year}]({year.Year}/)" : $"{year.Year}";
        string levels = string.Join("<br>", Enumerable.Range(1, year.DayCount)
                .Select(day => year.LocByDay.ContainsKey(day) ? "🟩" : "⬛")
                .Chunk(levelsPerLine)
                .Select(row => string.Concat(row)));
        string trophy = year.IsComplete ? "🏆" : "";
        readme.AppendLine($"| {yearCell} | {levels} | {year.SolvedCount}/{year.DayCount} | {trophy} |");
    }

    File.WriteAllText(Path.Combine(root, "README.md"), readme.ToString());
    Console.WriteLine($"Root: wrote README.md ({solved}/{total} days)");
}

void WriteYearReadme(YearProgress year) {
    var locByDay = year.LocByDay;

    var orderedLocs = locByDay.Values.OrderBy(loc => loc).ToList();
    var table = new StringBuilder();

    table.AppendLine("### Lines of code");
    table.AppendLine();
    // HTML, because a Markdown table can't do without a header row.
    table.AppendLine("<table>");
    foreach (int[] rowDays in Enumerable.Range(1, year.DayCount).Chunk(year.DaysPerRow)) {
        table.AppendLine("  <tr>");
        foreach (int day in rowDays) {
            table.AppendLine($"    <td align=\"center\">{CellFor(day, locByDay, orderedLocs)}</td>");
        }
        table.AppendLine("  </tr>");
    }
    table.AppendLine("</table>");

    table.AppendLine();
    table.AppendLine($"**Total:** {locByDay.Values.Sum()} LOC · **Days:** {year.SolvedCount}/{year.DayCount}");
    table.AppendLine();
    table.AppendLine("🟢 lowest · 🟡 · 🟠 · 🔴 highest (colors show relative rank across days)");

    File.WriteAllText(Path.Combine(root, year.Year.ToString(), "README.md"), table.ToString());
    Console.WriteLine($"{year.Year}: wrote README.md ({year.SolvedCount}/{year.DayCount} days)");
}

// The day number on top and its LOC below; days without a solution get a dash.
static string CellFor(int day, SortedDictionary<int, int> locByDay, List<int> orderedLocs) {
    string value = locByDay.TryGetValue(day, out int loc)
            ? $"{MarkerFor(loc, orderedLocs)} {loc}".Trim()
            : "—";
    return $"<b>Day {day}</b><br>{value}";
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

record YearProgress(int Year, SortedDictionary<int, int> LocByDay) {
    // Events have 25 days up to 2024, and 12 days since 2025.
    public int DayCount => Year >= 2025 ? 12 : 25;
    // 12 days make a 4x3 grid, 25 days make a 5x5 grid.
    public int DaysPerRow => DayCount == 12 ? 4 : 5;
    public int SolvedCount => LocByDay.Count;
    public bool IsComplete => SolvedCount == DayCount;
}