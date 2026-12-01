using System.Text.RegularExpressions;
using Range = (long Start, long End);

namespace AdventOfCode._2025;

[Challenge(2025, 5, "Cafeteria")]
internal class Day05_Cafeteria
{
    private readonly Range[] _ranges;
    private readonly long[] _ingredients;

    public Day05_Cafeteria()
    {
        var lines = ChallengeHelper.ReadAllLinesFromResourceFile().ToList();

        var emptyLine = lines.IndexOf(string.Empty);
        if (emptyLine == -1)
            throw new InvalidDataException("There is no empty line found");

        var rangeLines = lines.Take(emptyLine);
        var ingredientsLines = lines.Skip(emptyLine + 1);

        _ranges = [.. rangeLines
            .Select(x => Regex.Match(x, "(\\d+)-(\\d+)").Groups)
            .Select(g => (g[1].ToInt64(), g[2].ToInt64()))];

        _ingredients = [.. ingredientsLines.Select(long.Parse)];
    }

    [Part(1)]
    public void Part1()
    {
        var freshCount = _ingredients.Count(i => _ranges.Any(r => r.Start <= i && i <= r.End));

        Console.WriteLine($"Fresh ingredients: {freshCount}");
    }

    [Part(2)]
    public long Part2()
    {
        List<Range> normalized = [];

        foreach (var range in _ranges)
        {
            if (normalized.Count == 0)
            {
                normalized.Add(range);
                continue;
            }

            var ns = normalized.Select((r, i) => (Range: r, Index: i, Found: true))
                .FirstOrDefault(x => (x.Range.Start <= range.Start && x.Range.End >= range.Start)
                    || x.Range.End <= range.Start);

            var ne = normalized.Select((r, i) => (Range: r, Index: i, Found: true))
                .LastOrDefault(x => (x.Range.Start <= range.End && x.Range.End >= range.End)
                    || x.Range.Start >= range.End);


        }

        return normalized.Sum(x => x.End - x.Start + 1);
    }

    public long Part2Wrong()
    {
        List<Range> normalized = [];

        foreach (var range in _ranges)
        {
            if (normalized.Count == 0)
            {
                normalized.Add(range);
                continue;
            }

            // find first existing range where start is between
            var ns = normalized.Select((r, i) => (Range: r, Index: i, Found: true))
                .FirstOrDefault(x => x.Range.Start <= range.Start && x.Range.End >= range.Start);

            // find first existing range where end is between
            var ne = normalized.Select((r, i) => (Range: r, Index: i, Found: true))
                .FirstOrDefault(x => x.Range.Start <= range.End && x.Range.End >= range.End);

            if (ns.Found && ne.Found && ns.Index != ne.Index)
            {
                normalized[ns.Index] = new Range(ns.Range.Start, ne.Range.End);
                normalized.RemoveRange(ns.Index + 1, ne.Index - ns.Index);

                continue;
            }

            // find first existing range where start greater than end
            var nbs = normalized.Select((r, i) => (Range: r, Index: i, Found: true))
                .FirstOrDefault(x => x.Range.End >= range.Start);

            // find last existing range where start greater than end
            var nbe = normalized.Select((r, i) => (Range: r, Index: i, Found: true))
                .LastOrDefault(x => x.Range.Start <= range.End);

            if (nbs.Found && nbe.Found)
            {

            }
            else if (nbs.Found)
            {
                normalized.Insert(nbs.Index, range);
            }
            else if (nbe.Found)
            {
                normalized.Insert(nbe.Index + 1, range);
            }
        }

        long freshCount = normalized.Sum(x => x.End - x.Start + 1);
        return freshCount;
    }
}
