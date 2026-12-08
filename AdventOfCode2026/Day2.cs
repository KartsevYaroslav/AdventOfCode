public class Day2 : ISolvable<long>
{
    private const string Map = "roygbv";

    public long SolvePart1(string[] input) => SolveInternal(input.First());

    private static long SolveInternal(string input)
    {
        var res = 0;
        var cur = 0;
        foreach (var ch in input)
            do
            {
                res++;
            } while (Map[++cur % Map.Length] != ch);

        return res;
    }

    public long SolvePart2(string[] input)
    {
        var dictionary = input.First().GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
        var chars = new List<char>();
        foreach (var ch in Map.Skip(1).Append(Map.First()).Reverse())
        {
            if (!dictionary.TryGetValue(ch, out var value))
                continue;

            for (var i = 0; i < value; i++)
                chars.Add(ch);
        }

        var s = new string(chars.ToArray());
        return SolveInternal(s);
    }
}