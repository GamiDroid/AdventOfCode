using System.Text.RegularExpressions;

namespace AdventOfCode._2025;

[Challenge(2025, 8, "Playground")]
internal class Day08_Playground
{
    private readonly Coordinate[] _coordinates;

    public Day08_Playground()
    {
        var lines = ChallengeHelper.ReadAllLinesFromResourceFile();
        _coordinates = [.. lines
            .Select(l => Regex.Matches(l, "\\d+"))
            .Select(m => new Coordinate(X: m[0].ToInt32(), Y: m[1].ToInt32(), Z: m[2].ToInt32()))];
    }

    [Part(1)]
    public long Part1()
    {
        var distances = new Dictionary<(Coordinate C1, Coordinate C2), double>();

        foreach (var coordinate in _coordinates)
        {
            foreach (var other in _coordinates)
            {
                if (coordinate == other)
                    continue;

                if (distances.ContainsKey((coordinate, other)) || distances.ContainsKey((other, coordinate)))
                    continue;

                var dist = coordinate.Distance(other);
                distances.Add((coordinate, other), dist);
            }
        }

        var ordered = distances.Select(kv => (kv.Key.C1, kv.Key.C2, Distance: kv.Value))
            .OrderBy(x => x.Distance)
            .ToArray();

        List<List<Coordinate>> circuits = [];

        int count = 10;
        foreach (var sets in ordered)
        {
            var circuit1 = circuits.FirstOrDefault(l => l.Contains(sets.C1));
            var circuit2 = circuits.FirstOrDefault(l => l.Contains(sets.C2));

            if (circuit1 == null && circuit2 == null)
            {
                var newCircuit = new List<Coordinate>
                {
                    sets.C1,
                    sets.C2
                };

                count--;
                circuits.Add(newCircuit);
            }
            else if (circuit1 != null && circuit2 != null)
            {
                if (circuit1 == circuit2)
                    continue;

                count--;
                // add circuit2 coordinates to circuit1
                circuit1.AddRange(circuit2);
                // remove circuit2 from complete list
                circuits.Remove(circuit2);
            }
            else if (circuit1 != null && circuit2 == null)
            {
                count--;
                circuit1.Add(sets.C1);
            }
            else if (circuit2 != null && circuit1 == null)
            {
                count--;
                circuit2.Add(sets.C2);
            }

            if (count < 0)
                break;
        }

        return circuits.OrderByDescending(c => c.Count).Take(3).Select(c => c.Count).Aggregate((total, count) => total *= count);
    }

    public record struct Coordinate(int X, int Y, int Z)
    {
        public readonly double Distance(Coordinate other)
        {
            double x = Math.Pow(X - other.X, 2);
            double y = Math.Pow(Y - other.Y, 2);
            double z = Math.Pow(Z - other.Z, 2);

            return Math.Abs(Math.Sqrt(x + y + z));
        }
    }
}
