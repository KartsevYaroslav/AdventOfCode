using System.Text;

public class Day8 : ISolvable<string>
{
    public string SolvePart1(string[] input)
    {
        var seed = input.First().Split().Last();
        var pStart = int.Parse(input[1].Split().Last());
        var pLength = int.Parse(input[2].Split().Last());

        var builder = new StringBuilder(seed);
        var step = 0;
        var stack = new Stack<char>();

        while (builder.Length < pStart + pLength)
        {
            for (var i = 0; i < step + 1; i++)
                stack.Push(builder[step + i]);

            while (stack.Count > 0)
                builder.Append(stack.Pop());

            step++;
        }

        var resBuilder = new StringBuilder();
        for (var i = 0; i < pLength; i++)
            resBuilder.Append(builder[pStart - 1 + i]);

        return resBuilder.ToString();
    }

    public string SolvePart2(string[] input)
    {
        var seed = input.First().Split().Last();
        var pStart = int.Parse(input[1].Split().Last()) + 100000000000000 - 1;
        var pLength = int.Parse(input[2].Split().Last());

        var resBuilder = new StringBuilder();
        for (var i = pStart; i < pStart + pLength; i++)
            resBuilder.Append(FindLetterForIndex(i, seed));

        return resBuilder.ToString();
    }

    private static char FindLetterForIndex(long index, string seed)
    {
        while (true)
        {
            if (index < seed.Length)
                return seed[(int)index];

            var (step, diff) = GetNeededSteps(index - seed.Length + 1);
            index = step + step - diff - 2;
        }
    }


    private static (int steps, int diff) GetNeededSteps(long c)
    {
        var rPart = c * 2;
        for (long i = 1; i < int.MaxValue; i++)
        {
            var lPart = i * i + i;
            if (lPart < rPart)
                continue;

            var prev = i - 1;
            return ((int)i, (int)(c - (prev * prev + prev) / 2) - 1);
        }

        throw new Exception();
    }
}