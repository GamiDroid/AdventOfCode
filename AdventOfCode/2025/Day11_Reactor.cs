using System.Text.RegularExpressions;

namespace AdventOfCode._2025;

[Challenge(2025, 11, "Reactor")]
internal class Day11_Reactor
{
    private Dictionary<string, List<string>> _devices = [];

    public Day11_Reactor()
    {
        var input = ChallengeHelper.ReadAllTextFromResourceFile();

        var matches = Regex.Matches(input, "(\\w{3}): (.+)");
        foreach (var m in matches.Cast<Match>())
        {
            var device = m.Groups[1].Value;
            var outputs = m.Groups[2].Value.Split(' ', StringSplitOptions.TrimEntries).ToList();

            if (!_devices.TryGetValue(device, out var o))
            {
                _devices.Add(device, outputs);
            }
            else
            {
                o.AddRange(outputs);
            }

            foreach (var output in outputs)
            {
                if (!_devices.ContainsKey(output))
                    _devices[output] = [];
            }
        }
    }

    //[Part(1)]
    public int Part1()
    {
        int count = 0;

        Queue<PathState> queue = [];

        queue.Enqueue(new PathState("you"));

        while (queue.Count > 0)
        {
            var state = queue.Dequeue();
            if (state.Current == "out")
            {
                count++;
                continue;
            }

            foreach (var output in _devices[state.Current])
            {
                if (!state.HasVisited(output))
                {
                    var newState = new PathState(state.Current);
                    newState.SetCurrent(output);
                    queue.Enqueue(newState);
                }
            }
        }

        return count;
    }

    [Part(2)]
    public int Part2()
    {
        int count = 0;

        Queue<PathState> queue = [];

        queue.Enqueue(new PathState("svr"));

        while (queue.Count > 0)
        {
            var state = queue.Dequeue();
            if (state.Current == "out")
            {
                //if (state.HasVisited("dac") && state.HasVisited("fft"))
                    count++;
                continue;
            }

            foreach (var output in _devices[state.Current])
            {
                if (!state.HasVisited(output))
                {
                    var newState = new PathState(state.Current);
                    newState.SetCurrent(output);
                    queue.Enqueue(newState);
                }
            }
        }

        return count;
    }

    public class PathState
    {
        private readonly HashSet<string> _visited = [];
        public string Current { get; private set; }

        public PathState(string current)
        {
            Current = current;
            SetCurrent(current);
        }

        public void SetCurrent(string current)
        {
            Current = current;
            _visited.Add(current);
        }

        public bool HasVisited(string device) => _visited.Contains(device);
    }
}
