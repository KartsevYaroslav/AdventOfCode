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

            var indexWithoutSeed = index - seed.Length + 1;
            var prevStep = GetNeededSteps(indexWithoutSeed);
            var diff = (int)(indexWithoutSeed - (prevStep * prevStep + prevStep) / 2 - 1);
            index = prevStep + prevStep - diff;
        }
    }


    private static long GetNeededSteps(long c)
    {
        if (c <= 0)
            return 0;

        var n = (long)((Math.Sqrt(8.0 * c + 1) - 1) / 2);
        while (n * (n + 1) < 2 * c)
            n++;
        while (n > 1 && (n - 1) * n >= 2 * c)
            n--;
        
        return n - 1;
    }
}