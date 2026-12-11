using Shared;

internal class Day3 : ISolvable<long>
{
    public long SolvePart1(string[] input)
    {
        var charArray = input.ToCharArray();
        var iIndex = new Dictionary<int, List<(int, int)>>();
        var jIndex = new Dictionary<int, List<(int, int)>>();
        var pointIndex = new HashSet<(int, int)>();

        for (var i = 0; i < charArray.Length; i++)
        for (var j = 0; j < charArray[0].Length; j++)
        {
            if (charArray[i][j] != '#')
                continue;
            if (!iIndex.ContainsKey(i))
                iIndex[i] = new List<(int, int)>();

            if (!jIndex.ContainsKey(j))
                jIndex[j] = new List<(int, int)>();
            iIndex[i].Add((i, j));
            jIndex[j].Add((i, j));
            pointIndex.Add((i, j));
        }

        var res = 0L;
        while (pointIndex.Count > 0)
        {
            var (i, j) = pointIndex.First();

            pointIndex.Remove((i, j));
            foreach (var (i1, j1) in iIndex[i].Where(x => x != (i, j)))
            foreach (var (i2, j2) in jIndex[j].Where(x => Math.Abs(x.Item1 - i) == Math.Abs(j1 - j)))
            {
                if (!iIndex[i2].Contains((i2, j1)))
                    continue;

                res++;
            }

            iIndex[i].Remove((i, j));
            jIndex[j].Remove((i, j));
        }

        return res;
    }

    public long SolvePart2(string[] input)
    {
        var charArray = input.ToCharArray();
        var pointIndex = new HashSet<(int, int)>();

        for (var i = 0; i < charArray.Length; i++)
        for (var j = 0; j < charArray[0].Length; j++)
        {
            if (charArray[i][j] != '#')
                continue;
            pointIndex.Add((i, j));
        }

        var res = 0L;
        while (pointIndex.Count > 0)
        {
            var (i, j) = pointIndex.First();
            pointIndex.Remove((i, j));
            var visites = new List<(int, int)>();
            foreach (var (i1, j1) in pointIndex.Where(x => !visites.Contains(x)))
            {
                var dJ = charArray.Length + Math.Abs(j1 - j);
                var dI = charArray.Length + Math.Abs(i1 - i);
                var i2 = (i + dJ) % charArray.Length;
                var j2 = (j + dI) % charArray.Length;
                if (!pointIndex.Contains((i2, j2)))
                    continue;

                visites.Add((i2, j2));

                var i3 = (i1 + dJ) % charArray.Length;
                var j3 = (j1 + dI) % charArray.Length;
                if (pointIndex.Contains((i3, j3)) && Verify((i, j), (i1, j1), (i2, j2), (i3, j3)))
                    res++;
                
            }
        }

        return res;
    }

    private static bool Verify(Point p1, Point p2, Point p3, Point p4)
    {
        var side = p1.GetDistance(p2);
        return p1.GetDistance(p3) == side && p2.GetDistance(p4) == side && p2.GetDistance(p4) == side &&
               p1.GetDistance(p4) == p2.GetDistance(p3);
    }
}