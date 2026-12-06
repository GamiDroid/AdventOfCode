namespace AdventOfCode._2026;

[Challenge(2026, 2, "Fulminating Farmland")]
public sealed class Day02_FulminatingFarmland
{
    private string _program;

    public Day02_FulminatingFarmland()
    {
        _program = ChallengeHelper.ReadAllTextFromResourceFile();
    }

    [Part(1)]
    public int Part1()
    {
        const string pattern = "roygbv";

        int pp = 0;
        int distance = 0;
        foreach (char c in _program)
        {
            if (c == pattern[pp])
            {
                // Move to the next color pattern;
                // Pattern pointer does not move if the color is not the next in the pattern.
                distance += 6;
                continue;
            }

            do
            {
                distance++;
                pp++;

                if (pp == pattern.Length)
                {
                    pp = 0;
                }
            }
            while (c != pattern[pp]);
        }

        return distance;
    }

    [Part(2)]
    public int Part2()
    {
        const string pattern = "roygbv";

        int pp = 0;
        int distance = 6;

        var options = _program.GroupBy(p => p).ToDictionary(g => g.Key, g => g.Count());

        while (options.Count > 0)
        {
            var c = pattern[pp];

            if (options.TryGetValue(c, out int count))
            {
                distance += 6 * (count - 1);
                options.Remove(c);
            }

            if (options.Count == 0)
            {
                break;
            }

            int found = 0;
            do
            {
                distance++;
                pp++;

                if (pp == pattern.Length)
                {
                    pp = 0;
                }

                if (options.ContainsKey(pattern[pp]))
                    found++;
            }
            while (found < options.Count);
        }

        return distance;
    }
}
