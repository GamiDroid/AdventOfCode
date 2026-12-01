using System.Text.RegularExpressions;

using Region = (int W, int H, int[] Presents);

namespace AdventOfCode._2025;

[Challenge(2025, 12, "Christmas Tree Farm")]
internal class Day12_ChristmasTreeFarm
{
    private readonly Dictionary<int, Map<char>> _shapes;
    private readonly Region[] _regions;

    public Day12_ChristmasTreeFarm()
    {
        var input = ChallengeHelper.ReadAllTextFromResourceFile();

        _shapes = Regex.Matches(input, "(\\d):\\r\\n([#\\.]{3}\\r\\n[#\\.]{3}\\r\\n[#\\.]{3})", RegexOptions.Multiline)
            .Select(m => m.Groups)
            .Select(g => (Index: g[1].ToInt32(), Shape: new Map<char>([.. g[2].Value.Split("\r\n").Select(s => s.ToArray())])))
            .ToDictionary(x => x.Index, x => x.Shape);

        _regions = [.. Regex.Matches(input, "(\\d+)x(\\d+): ((?: ?\\d+){6})")
            .Select(m => m.Groups)
            .Select(g => (g[1].ToInt32(), g[2].ToInt32(), g[3].Value.Split(' ').Select(int.Parse).ToArray()))];
    }

    [Part(1)]
    public int Part1()
    {
        int successCount = 0;

        foreach (var region in _regions)
        {
            successCount += RegionCanFitAllPresents(region) ? 1 : 0;
        }

        return successCount;
    }

    private bool RegionCanFitAllPresents(Region region)
    {
        var regionSize = region.W * region.H;
        var minPresentSize = GetMinPresentSize(region);

        if (minPresentSize > regionSize)
            return false;

        var regionMap = new Map<int>(region.W, region.H, 0);

        var neededShapes = ListNeededShapes(region.Presents);



        var turned = Turn(_shapes[0]);

        return true;
    }

    private static int[] ListNeededShapes(int[] presents)
    {
        List<int> neededShapes = new List<int>();
        for (int i = 0; i < presents.Length; i++)
        {
            for (int j = 0; j < presents[i]; j++)
            {
                neededShapes.Add(i);
            }
        }

        return [.. neededShapes];
    }

    private Map<char> Trim(Map<char> shape)
    {
        Location start = new(-1, -1), end = new(-1, -1);
        foreach (var p in shape.Enumerate())
        {
            if (p.Value == '#')
            {
                if (start == new Location(-1, -1))
                    start = p.Location;

                end = p.Location;
            }
        }

        var w = end.X - start.X;
        var h = end.Y - start.Y;

        if (w == 3 && h == 3)
            return shape;

        var newShape = new Map<char>(w, h, '.');
        for (var x = start.X; x < end.X; x++)
        {
            for (var y = start.Y; y < end.Y; y++)
            {
                // TODO: THIS IS NOT CORRECT
                newShape[0, 0] = shape[x, y];
            }
        }

        return newShape;
    }

    private Map<char> Turn(Map<char> shape)
    {
        var newShape = new Map<char>(shape);

        newShape[0, 0] = shape[0, 2];
        newShape[2, 0] = shape[0, 0];

        newShape[2, 2] = shape[2, 0];
        newShape[0, 2] = shape[2, 2];

        newShape[1, 0] = shape[0, 1];
        newShape[2, 1] = shape[1, 0];

        newShape[1, 2] = shape[2, 1];
        newShape[0, 1] = shape[1, 2];

        return newShape;
    }

    private int GetMinPresentSize(Region region)
    {
        int minPresentSize = 0;
        for (int i = 0; i < region.Presents.Length; i++)
        {
            if (region.Presents[i] == 0)
                continue;

            minPresentSize += GetShapeSize(_shapes[i]) * region.Presents[i];
        }

        return minPresentSize;
    }

    private static int GetShapeSize(Map<char> shape)
    {
        return shape.EnumerateValues().Count(x => x == '#');
    }
}
