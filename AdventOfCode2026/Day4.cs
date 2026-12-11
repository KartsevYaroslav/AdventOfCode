public class Day4 : ISolvable<long>
{
    public long SolvePart1(string[] input)
        => input.Select(x => SolveInternal(x.ToCharArray())).Sum();

    public long SolvePart2(string[] input)
    {
        var line = string.Join("", input).ToCharArray();

        return SolveInternal(line);
    }

    private long SolveInternal(char[] line)
    {
        for (var i = 1; i < line.Length; i++)
            if (Verify(line, i, i))
                return i;

        return line.Length;
    }

    private bool Verify(char[] line, int subLength, int curI)
    {
        if (curI >= line.Length)
            return true;

        var set = new HashSet<int>();
        for (var i = 0; i < subLength; i++)
        {
            if (curI + i >= line.Length)
                return true;

            if (line[curI + i] == '?')
                continue;

            if (line[i] == '?')
            {
                set.Add(i);
                line[i] = line[curI + i];
            }

            if (line[i] == line[curI + i])
                continue;

            foreach (var i1 in set)
                line[i1] = '?';

            return false;
        }

        var res = Verify(line, subLength, curI + subLength);
        foreach (var i in set)
            line[i] = '?';
        return res;
    }
}