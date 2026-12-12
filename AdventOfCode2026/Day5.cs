public class Day5 : ISolvable<long>
{
    public long SolvePart1(string[] input)
    {
        var ops = GetOps();
        var instr = GetInstr(input);

        var nums = new HashSet<long> { 0 };
        for (var i = 0; i < instr.Length; i++)
            Permutate(instr, i, 0, 0, nums, ops);

        return nums.Sum();
    }

    public long SolvePart2(string[] input)
    {
        var ops = GetOps();
        var instr = GetInstr(input);

        var nums = new HashSet<long>();
        for (var i = 0; i < instr.Length; i++)
            Permutate1(instr, i, 0, nums, ops);

        return nums.Sum();
    }

    private static Operation[] GetInstr(string[] input)
    {
        return input.First().Replace("[", "").Replace("]", "").Split().Select(x =>
        {
            if (x.Length == 1)
                return new Operation("app", x[0] - '0', 0);

            if (x.StartsWith('*'))
                return new Operation("*", x[1] - '0', 0);

            if (x.StartsWith('/'))
                return new Operation("/", x[1] - '0', 0);

            if (x.StartsWith('o'))
                return new Operation("oct", 0, 0);

            if (x.StartsWith('b'))
                return new Operation("bksp", 0, 0);

            return new Operation(">", x[0] - '0', x.Last() - '0');
        }).ToArray();
    }

    private void Permutate(Operation[] instr, int curI, long curNum, int pressed, HashSet<long> nums,
        Dictionary<string, Func<long, (int l, int r), long>> ops)
    {
        if (pressed == 3)
            return;

        var newNum = Apply(instr[curI], curNum, ops);
        nums.Add(newNum);

        for (var i = 0; i < instr.Length; i++)
            Permutate(instr, i, newNum, pressed + 1, nums, ops);
    }

    private long Apply(Operation instr, long curNum, Dictionary<string, Func<long, (int l, int r), long>> ops)
        => ops[instr.Op](curNum, (instr.L, instr.R));

    private long Replace(long num, (int l, int r) op)
    {
        var s = num.ToString().ToCharArray();

        for (var i = 0; i < s.Length; i++)
            if (s[i] == '0' + op.l)
                s[i] = (char)('0' + op.r);

        return long.Parse(string.Join("", s));
    }


    private Dictionary<string, Func<long, (int l, int r), long>> GetOps()
    {
        return new Dictionary<string, Func<long, (int l, int r), long>>
        {
            ["app"] = (x, y) => x == 0 ? y.l : x * 10 + y.l,
            ["*"] = (x, y) => x * y.l,
            ["/"] = (x, y) => x / y.l,
            [">"] = Replace,
            ["oct"] = (x, _) => long.Parse(Convert.ToString(x, 8)),
            ["bksp"] = (x, _) => x / 10
        };
    }

    private void Permutate1(Operation[] instr, int curI, long curNum, HashSet<long> nums,
        Dictionary<string, Func<long, (int l, int r), long>> ops)
    {
        var newNum = Apply(instr[curI], curNum, ops);
        if (newNum == curNum || newNum == 0)
            return;

        if (newNum > 9999)
            return;

        if (!nums.Add(newNum))
            return;

        for (var i = 0; i < instr.Length; i++) Permutate1(instr, i, newNum, nums, ops);
    }

    private record Operation(string Op, int L, int R);
}