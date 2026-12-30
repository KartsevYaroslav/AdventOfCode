using Shared;
using Weights = System.Collections.Generic.Dictionary<(Shared.Direction from, Shared.Direction to), long>;

public class Day12 : ISolvable<long>
{
    private const int Expansions = 8;

    public long SolvePart1(string[] input)
    {
        var rooms = string
            .Join("\n", input)
            .Trim()
            .Split("\n\n\n")
            .Select(x => x.Split("\n\n"))
            .Select(x => (
                Name: x[0].Split('"')[1][0],
                Recursive: x[1].Split('\n').ToCharArray(),
                Mundane: x[2].Split('\n').ToCharArray()))
            .ToList();

        var freeCell = Direction
            .AllDirect
            .SelectMany(_ => Direction.AllDirect, (from, to) => (from, to))
            .Where(x => x.from != x.to)
            .ToDictionary(x => x, _ => 0L);
        var cells = new Dictionary<char, Weights> { ['.'] = freeCell, ['#'] = [] };

        var weights = rooms.ToDictionary(x => x.Name, x => GetWeights(x.Mundane, cells));
        for (var i = 0; i <= Expansions; i++)
            weights = rooms.ToDictionary(x => x.Name, x => GetWeights(x.Recursive, weights));

        return weights['T'][(Direction.West, Direction.East)];
    }

    private static Weights GetWeights(char[][] map, Dictionary<char, Weights> cells)
    {
        var middle = map.Length / 2;
        var doors = Direction.AllDirect.ToDictionary(x => new Point(middle + x.Dx * middle, middle + x.Dy * middle));
        var result = new Weights();

        foreach (var (start, startSide) in doors)
        {
            var visited = new HashSet<(Point, Direction)>();
            var queue = new PriorityQueue<(Point, Direction), long>();
            queue.Enqueue((start, startSide), 0);

            while (queue.TryDequeue(out var state, out var turns))
            {
                if (!visited.Add(state))
                    continue;

                var (cur, enter) = state;
                var cell = cells[map.At(cur)];

                if (doors.TryGetValue(cur, out var side) && cell.TryGetValue((enter, side), out var lastWeight))
                    result[(startSide, side)] = Math.Min(
                        turns + lastWeight,
                        result.GetValueOrDefault((startSide, side), long.MaxValue));

                foreach (var next in map.GetDirectNeighbours(cur))
                    if (cell.TryGetValue((enter, next - cur), out var weight))
                        queue.Enqueue((next, cur - next), turns + weight + 1);
            }
        }

        return result;
    }
}
