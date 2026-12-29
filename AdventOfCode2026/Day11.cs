public class Day11 : ISolvable<long>
{
    private const long Target = 2026;

    public long SolvePart1(string[] input)
        => input.Select(Parse).Aggregate(Target, (x, op) => op.Apply(x));

    public long SolvePart2(string[] input)
        => input
            .Select(Parse)
            .Reverse()
            .Aggregate(
                new List<Segment> { new(Target, Target + 1) },
                (current, op) => Merge(current.SelectMany(op.Undo)))
            .Sum(s => s.Length);

    private static List<Segment> Merge(IEnumerable<Segment> segments)
    {
        var merged = new Stack<Segment>();
        foreach (var next in segments.OrderBy(s => s.L))
        {
            if (merged.TryPeek(out var last) && last.R == next.L)
            {
                merged.Pop();
                merged.Push(new Segment(last.L, next.R));
            }
            else
                merged.Push(next);
        }

        return merged.ToList();
    }

    private static Operation Parse(string line)
    {
        var parts = line.Split();
        var isAdd = parts[3] == "+";
        var num = long.Parse(isAdd ? parts[4] : parts[2]);

        if (parts.Length == 5)
            return new Operation(isAdd, num, new Segment(long.MinValue, long.MaxValue), new Segment(0, 0));

        var edge = long.Parse(parts[8]);
        return parts[7] == "<"
            ? new Operation(isAdd, num, new Segment(long.MinValue, edge), new Segment(edge, long.MaxValue))
            : new Operation(isAdd, num, new Segment(edge + 1, long.MaxValue), new Segment(long.MinValue, edge + 1));
    }

    // [L, R)
    private readonly record struct Segment(long L, long R)
    {
        public long Length => R - L;
        public bool Contains(long x) => L <= x && x < R;
        public Segment Intersect(Segment o) => new(Math.Max(L, o.L), Math.Min(R, o.R));
    }

    private class Operation(bool isAdd, long num, Segment matched, Segment notMatched)
    {
        public long Apply(long x)
        {
            if (!matched.Contains(x))
                return x;

            return isAdd ? x + num : num - x;
        }

        public IEnumerable<Segment> Undo(Segment s)
        {
            var source = isAdd
                ? new Segment(s.L - num, s.R - num)
                : new Segment(num - s.R + 1, num - s.L + 1);

            return new[] { source.Intersect(matched), s.Intersect(notMatched) }
                .Where(x => x.Length > 0);
        }
    }
}
