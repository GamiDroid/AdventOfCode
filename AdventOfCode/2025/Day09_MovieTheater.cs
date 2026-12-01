using System.Text.RegularExpressions;
using Coordinate = (int X, int Y);

namespace AdventOfCode._2025;

[Challenge(2025, 9, "Movie Theater")]
internal class Day09_MovieTheater
{
    private readonly Coordinate[] _tiles;

    public Day09_MovieTheater()
    {
        var lines = ChallengeHelper.ReadAllLinesFromResourceFile();
        _tiles = [.. lines
            .Select(l => Regex.Match(l, "(\\d+),(\\d+)"))
            .Select(m => (X: m.Groups[1].ToInt32(), Y: m.Groups[2].ToInt32()))];
    }

    [Part(1)]
    public long Part1()
    {
        long largest = 0;
        foreach (var tile in _tiles)
        {
            foreach (var tile2 in _tiles)
            {
                if (tile == tile2)
                    continue;

                if (tile.Y > tile2.Y)
                    continue;

                long distX = Math.Abs(tile2.X - tile.X) + 1;
                long distY = Math.Abs(tile2.Y - tile.Y) + 1;

                long i = distX * distY;
                if (i > largest)
                    largest = i;
            }
        }

        return largest;
    }
}
