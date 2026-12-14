public class Day6 : ISolvable<string>
{
    public string SolvePart1(string[] input)
    {
        var graph = GetGraph(input);

        while (graph.Count > 1)
            foreach (var (key, val) in graph.Where(x => x.Value.Count < 4).ToList().Select(kvp => kvp))
            {
                graph.Remove(key);
                foreach (var other in val) graph[other].Remove(key);
            }

        return graph.First().Key.ToString();
    }

    public string SolvePart2(string[] input)
    {
        var graph = GetGraph(input);

        var c1 = (47, 30);
        var c2 = (29, 59);
        var c3 = (56, 35);

        var corners = graph.Where(x => x.Value.Count < 3).Select(x => x.Key).ToList();
        var cornersCoordinates = CornersCoordinates(graph, corners, [c1, c2, c3]);
        var permutations = GetPermutations(cornersCoordinates);

        var turns = new[] { 1, 2, 3, corners[0], corners[1], corners[2], corners[3] }
            .Select(x => GetTurns(graph, x, 2026)).ToList();
        foreach (var l in permutations)
        {
            var valid = true;
            for (var i = 0; i < l.Count; i++)
                valid &= GetTurns(c1, l[i]) == GetTurns(graph, 1, corners[i]) &&
                         GetTurns(c2, l[i]) == GetTurns(graph, 2, corners[i]) &&
                         GetTurns(c3, l[i]) == GetTurns(graph, 3, corners[i]);

            if (!valid)
                continue;

            List<(int, int)> allPoints = [c1, c2, c3, .. l];
            foreach (var candidate in ManhattanCircle(l[0], turns[3]))
            {
                valid = true;
                for (var j = 0; j < allPoints.Count; j++)
                    valid &= GetTurns(allPoints[j], candidate) == turns[j];
                if (valid)
                    return candidate.ToString();
            }
        }

        return "";
    }

    private List<(int, int)> CornersCoordinates(Dictionary<int, HashSet<int>> graph, List<int> corners,
        (int, int)[] known)
    {
        var xIndex = new Dictionary<int, List<(int, int)>>();
        var yIndex = new Dictionary<int, List<(int, int)>>();
        foreach (var corner in corners)
        {
            var turns1 = GetTurns(graph, 1, corner);
            var turns2 = GetTurns(graph, 2, corner);
            var turns3 = GetTurns(graph, 3, corner);

            foreach (var candidate in ManhattanCircle(known[0], turns1).Distinct())
            {
                var t2 = GetTurns(known[1], candidate);
                var t3 = GetTurns(known[2], candidate);
                if (t2 != turns2 || t3 != turns3)
                    continue;

                if (!xIndex.ContainsKey(candidate.Item1))
                    xIndex[candidate.Item1] = new List<(int, int)>();

                if (!yIndex.ContainsKey(candidate.Item2))
                    yIndex[candidate.Item2] = new List<(int, int)>();

                xIndex[candidate.Item1].Add(candidate);
                yIndex[candidate.Item2].Add(candidate);
            }
        }


        var cornersCoordinates = new List<(int, int)>();
        foreach (var (_, points) in xIndex.Where(x => x.Value.Count == 2))
            if (points[0].Item2 - points[1].Item2 == 40)
                cornersCoordinates.AddRange(points);
        return cornersCoordinates;
    }

    private static IEnumerable<(int, int)> ManhattanCircle((int, int) center, int r)
    {
        for (var i = 0; i <= r; i++)
            foreach (var (dx, dy) in new[] { (i, r - i), (-i, r - i), (-i, i - r), (i, i - r) })
                yield return (center.Item1 + dx, center.Item2 + dy);
    }

    private static int GetTurns((int, int) point, (int, int) candidate)
        => Math.Abs(candidate.Item1 - point.Item1) + Math.Abs(candidate.Item2 - point.Item2);

    private IEnumerable<List<(int, int)>> GetPermutations(List<(int, int)> list)
    {
        if (list.Count <= 1)
        {
            yield return new List<(int, int)>(list);
            yield break;
        }

        for (var i = 0; i < list.Count; i++)
        {
            var rest = new List<(int, int)>(list);
            rest.RemoveAt(i);
            foreach (var perm in GetPermutations(rest))
            {
                perm.Insert(0, list[i]);
                yield return perm;
            }
        }
    }

    private int GetTurns(Dictionary<int, HashSet<int>> graph, int start, int end)
    {
        var queue = new Queue<(int node, int turns)>();
        queue.Enqueue((start, 0));
        var visited = new HashSet<int> { start };
        while (queue.Count != 0)
        {
            var (node, turn) = queue.Dequeue();
            if (node == end)
                return turn;
            turn++;

            foreach (var other in graph[node].Where(x => !visited.Contains(x)))
            {
                visited.Add(other);

                queue.Enqueue((other, turn));
            }
        }

        throw new InvalidOperationException();
    }

    private Dictionary<int, HashSet<int>> GetGraph(string[] input)
    {
        var dict = new Dictionary<int, HashSet<int>>();
        foreach (var line in input)
        {
            var split = line.Split('-');

            var id = int.Parse(split[0]);
            if (!dict.ContainsKey(id))
                dict[id] = new HashSet<int>();

            foreach (var other in split[1].Split(',').Select(int.Parse))
            {
                if (!dict.ContainsKey(other))
                    dict[other] = new HashSet<int>();

                dict[id].Add(other);
                dict[other].Add(id);
            }
        }

        return dict;
    }
}