namespace AdventOfCode2026;

public class Day1 : ISolvable<long>
{
    public long SolvePart1(string[] input)
        => SolveInternal(input, x => -x);

    public long SolvePart2(string[] input)
        => SolveInternal(input, x => x);
    private static long SolveInternal(string[] input, Func<int, int> predicate)
    {
        return input
            .Select(long.Parse)
            .GroupBy(x => x)
            .OrderBy(x => predicate(x.Count()))
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((x, y) => x * y);
    }
}