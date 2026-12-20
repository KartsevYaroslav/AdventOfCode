using Microsoft.Z3;
using Shared;

public class Day7 : ISolvable<string>
{
    public string SolvePart1(string[] input) => SolveInternal(input, "SHOVEL").ToString();

    public string SolvePart2(string[] input) => SolveInternal(input, "X").ToString();

    private static Point SolveInternal(string[] input, string node)
    {
        using var ctx = new Context();
        var solver = ctx.MkSolver();
        foreach (var line in input)
        {
            var parts = line.Split();
            _ = parts[2] switch
            {
                "at" => GetCoordinates(parts),
                "between" => GetBetween(parts),
                _ => GetDiff(parts)
            };
        }

        if (solver.Check() != Status.SATISFIABLE)
            throw new InvalidOperationException("Unsolvable");

        var eval = (RatNum)solver.Model.Eval(ctx.MkRealConst($"{node}_X"));
        var eval1 = (RatNum)solver.Model.Eval(ctx.MkRealConst($"{node}_Y"));
        return (eval.Numerator.Int, eval1.Numerator.Int);

        int GetCoordinates(string[] parts)
        {
            var coordinates = parts[3].Split(',').Select(int.Parse).ToList();
            var x = ctx.MkRealConst($"{parts[0]}_X");
            var y = ctx.MkRealConst($"{parts[0]}_Y");

            solver.Add(ctx.MkEq(ctx.MkInt(coordinates[0]), x));
            solver.Add(ctx.MkEq(ctx.MkInt(coordinates[1]), y));

            return 0;
        }

        int GetDiff(string[] parts)
        {
            var diff = parts[2].Split(',').Select(int.Parse).ToArray();
            var lX = ctx.MkRealConst($"{parts[0]}_X");
            var lY = ctx.MkRealConst($"{parts[0]}_Y");

            var rX = ctx.MkRealConst($"{parts.Last()}_X");
            var rY = ctx.MkRealConst($"{parts.Last()}_Y");

            var dX = ctx.MkInt(diff[0]);
            var dY = ctx.MkInt(diff[1]);
            solver.Add(ctx.MkEq(ctx.MkAdd(rX, dX), lX));
            solver.Add(ctx.MkEq(ctx.MkAdd(rY, dY), lY));

            return 0;
        }

        int GetBetween(string[] parts)
        {
            var x = ctx.MkRealConst($"{parts[0]}_X");
            var y = ctx.MkRealConst($"{parts[0]}_Y");

            var lX = ctx.MkRealConst($"{parts[3]}_X");
            var lY = ctx.MkRealConst($"{parts[3]}_Y");

            var rX = ctx.MkRealConst($"{parts.Last()}_X");
            var rY = ctx.MkRealConst($"{parts.Last()}_Y");

            solver.Add(ctx.MkEq(ctx.MkAdd(lX, rX), ctx.MkAdd(x, x)));
            solver.Add(ctx.MkEq(ctx.MkAdd(lY, rY), ctx.MkAdd(y, y)));

            return 0;
        }
    }
}