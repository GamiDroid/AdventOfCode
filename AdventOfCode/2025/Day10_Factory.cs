using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AdventOfCode._2025;

[Challenge(2025, 10, "Factory")]
internal class Day10_Factory
{
    private readonly (string Indicators, int[][] Buttons, int[] Joltage)[] _inputs;

    public Day10_Factory()
    {
        var lines = ChallengeHelper.ReadAllTextFromResourceFile();
        _inputs = [.. Regex.Matches(lines, "\\[([\\.#]+)\\]\\s(\\(.+\\))\\s\\{(.+)\\}")
            .Select(x => x.Groups)
            .Select(g => (Indicators: g[1].Value, Buttons: g[2].Value, Joltage: g[3].Value))
            .Select(x => (x.Indicators,
                Buttons: x.Buttons.Split(' ').Select(b => b[1..^1].Split(',').Select(int.Parse).ToArray()).ToArray(),
                Joltage: x.Joltage.Split(',').Select(int.Parse).ToArray()))];
    }

    [Part(1)]
    public int Part1()
    {
        int sum = 0;
        foreach (var input in _inputs)
        {
            var queue = new Queue<(List<int> Buttons, int Lights)>();
            var visited = new HashSet<(int Button, int Lights)>();

            // Add all buttons to a queue
            for (int i = 0; i < input.Buttons.Length; i++)
            {
                queue.Enqueue(([i], 0));
            }

            var indicators = IndicatorsToInt(input.Indicators);

            bool found = false;
            while (queue.TryDequeue(out var state) && !found)
            {
                // get the last button
                var btnIdx = state.Buttons[^1];
                var button = input.Buttons[btnIdx];

                int lights = state.Lights;

                if (visited.Contains((btnIdx, lights)))
                    continue;

                for (int i = 0; i < button.Length; i++)
                {
                    // invert lights using XOR
                    lights ^= 1 << button[i];
                }

                visited.Add((btnIdx, lights));

                if (lights == indicators)
                {
                    sum += state.Buttons.Count;
                    found = true;
                }
                else if (lights != 0)
                {
                    // Add all buttons to a queue
                    for (int i = 0; i < input.Buttons.Length; i++)
                    {
                        List<int> newButtons = [.. state.Buttons];
                        newButtons.Add(i);

                        queue.Enqueue((newButtons, lights));
                    }
                }
            }
        }

        return sum;
    }

    private static int IndicatorsToInt(ReadOnlySpan<char> chars)
    {
        int x = 0;
        for (int i = 0; i < chars.Length; i++)
        {
            if (chars[i] == '#')
                x |= 1 << i;
        }

        return x;
    }
}
