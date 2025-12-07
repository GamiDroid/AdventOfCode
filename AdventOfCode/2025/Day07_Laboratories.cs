namespace AdventOfCode._2025;

[Challenge(2025, 7, "Laboratories")]
internal class Day07_Laboratories
{
    private readonly Map<char> _map;
    public Day07_Laboratories()
    {
        var lines = ChallengeHelper.ReadAllLinesFromResourceFile();
        _map = Map.Create(lines);
    }

    [Part(1)]
    public int Part1()
    {
        var start = FindStart(_map);

        HashSet<Location> visited = [];
        Queue<Location> beams = new();
        beams.Enqueue(start);
        visited.Add(start);

        var counter = 0;
        while (beams.TryDequeue(out var beam))
        {
            var newLocation = beam.Move(0, 1);
            if (!_map.IsValidLocation(newLocation))
                continue;

            if (visited.Contains(newLocation))
                continue;

            visited.Add(newLocation);

            if (_map[newLocation] == '^')
            {
                counter++;

                var left = newLocation.Move(-1, 0);
                if (_map.IsValidLocation(left) && !visited.Contains(left))
                {
                    visited.Add(left);
                    beams.Enqueue(left);
                }

                var right = newLocation.Move(+1, 0);
                if (_map.IsValidLocation(right) && !visited.Contains(right))
                {
                    visited.Add(right);
                    beams.Enqueue(right);
                }
            }
            else
            {
                beams.Enqueue(newLocation);
                visited.Add(newLocation);
            }
        }

        return counter;
    }

    private static Location FindStart(Map<char> map)
    {
        foreach (var tile in map.Enumerate())
        {
            if (tile.Value == 'S')
                return tile.Location;
        }

        throw new InvalidDataException("Unable to find start");
    }
}
