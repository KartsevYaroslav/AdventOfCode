using System.Numerics;
using Shared;

public class Day10 : ISolvable<long>
{
    private static readonly Point[] Directions = [(1, 0), (0, 1), (-1, 0), (0, -1)];

    public long SolvePart1(string[] input)
    {
        var res = 1L;
        foreach (var region in GetRegions(input))
        {
            var graph = GetGraph(region);
            var distances = GetDistances(graph, Find(region, 'S'));

            res *= Find(region, '@').Sum(x => distances[x]);
        }

        return res;
    }

    public long SolvePart2(string[] input)
    {
        var res = 1L;
        foreach (var region in GetRegions(input))
        {
            var graph = GetGraph(region);
            var distances = GetDistances(graph, Find(region, 'S'));

            res *= GetMinTurns(graph, distances, Find(region, '@'), region[0].Length);
        }

        return res;
    }

    private static IEnumerable<char[][]> GetRegions(string[] input)
        => string.Join('\n', input)
            .Trim()
            .Split("\n\n")
            .Select(x => x.Split('\n').ToCharArray());

    private static List<Point> Find(char[][] region, char c)
        => region.GetAllPoints().Where(x => region.At(x) == c).ToList();

    private static Dictionary<Point, Point[]> GetGraph(char[][] region)
        => region.GetAllPoints()
            .Where(p => region.At(p) != '#')
            .ToDictionary(
                p => p,
                p => Directions.Select(d => region.At(p + d) == '#' ? p : p + d).ToArray());

    private static Dictionary<Point, int> GetDistances(Dictionary<Point, Point[]> graph, List<Point> ends)
    {
        var distances = ends.ToDictionary(x => x, _ => 0);
        var queue = new Queue<Point>(ends);
        while (queue.TryDequeue(out var p))
            foreach (var next in graph[p])
                if (distances.TryAdd(next, distances[p] + 1))
                    queue.Enqueue(next);

        return distances;
    }

    private static int GetMinTurns(
        Dictionary<Point, Point[]> graph,
        Dictionary<Point, int> distances,
        List<Point> robots,
        int width)
    {
        var bits = BitOperations.Log2((uint)graph.Keys.Max(GetIndex)) + 1;

        var best = new Dictionary<UInt128, int> { [GetKey(robots)] = 0 };
        var queue = new PriorityQueue<(List<Point> positions, int turns), int>();
        queue.Enqueue((robots, 0), 0);

        while (queue.TryDequeue(out var state, out _))
        {
            var turns = state.turns + 1;
            for (var i = 0; i < Directions.Length; i++)
            {
                var points = state.positions.Select(x => graph[x][i]).ToList();
                var left = points.Max(x => distances[x]);
                if (left == 0)
                    return turns;

                var key = GetKey(points);
                if (best.TryGetValue(key, out var known) && known <= turns)
                    continue;

                best[key] = turns;
                queue.Enqueue((points, turns), turns + left);
            }
        }

        throw new Exception("Unsolvable");

        int GetIndex(Point p) => p.X * width + p.Y;

        UInt128 GetKey(List<Point> points)
            => points.Aggregate(UInt128.Zero, (key, p) => (key << bits) | (UInt128)GetIndex(p));
    }
}
