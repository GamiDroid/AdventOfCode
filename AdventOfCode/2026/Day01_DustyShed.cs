namespace AdventOfCode._2026;

[Challenge(2026, 1, "Dusty Shed")]
public sealed class Day01_DustyShed
{
    private readonly int[] _numbers;

    public Day01_DustyShed()
    {
        var input = ChallengeHelper.ReadAllLinesFromResourceFile();

        _numbers = input.Select(int.Parse).ToArray();
    }

    [Part(1)]
    public int Part01()
    {
        var result = _numbers
            .GroupBy(n => n)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .Aggregate((n1, n2) => n1 * n2);

        return result;
    }

    [Part(2)]
    public int Part02()
    {
        var result = _numbers
            .GroupBy(n => n)
            .OrderBy(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .Aggregate((n1, n2) => n1 * n2);

        return result;
    }
}
