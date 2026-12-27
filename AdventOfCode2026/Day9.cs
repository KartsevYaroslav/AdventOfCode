using Shared;

public sealed class Day9 : ISolvable<long>
{
    private static readonly Dictionary<char, (Point d1, Point d2, int weight)> Pipes = new()
    {
        ['|'] = ((-1, 0), (+1, 0), 2),
        ['-'] = ((0, -1), (0, +1), 3),
        ['F'] = ((+1, 0), (0, +1), 5),
        ['7'] = ((+1, 0), (0, -1), 7),
        ['L'] = ((-1, 0), (0, +1), 11),
        ['J'] = ((-1, 0), (0, -1), 13)
    };

    public long SolvePart1(string[] input) => GetResult(BuildBoard(input.ToCharArray()).Graph);

    public long SolvePart2(string[] input)
    {
        var board = BuildBoard(input.ToCharArray());
        SolveInternal(board);
        return GetResult(board.Graph);
    }

    private static long GetResult(IReadOnlyDictionary<Point, (Point conn1, Point conn2)> graph)
        => graph.Sum(pair =>
        {
            var (key, (conn1, conn2)) = pair;
            var d1 = conn1 - key;
            var d2 = conn2 - key;
            var weight = Pipes.Values
                .First(p => (p.d1, p.d2) == (d1, d2) || (p.d1, p.d2) == (d2, d1))
                .weight;
            return weight * (1L + key.X + key.Y * 1000);
        });

    private static Board BuildBoard(char[][] array)
    {
        var board = new Board(array);
        foreach (var point in board.Unprocessed.ToList())
            Verify(board, point);

        return board;
    }

    private static bool SolveInternal(Board board)
    {
        if (board.Unprocessed.Count == 0)
            return true;

        var candidates = board
            .Unprocessed
            .Where(board.IsChainEnd)
            .OrderBy(x => board.TurnsOf(x).Count)
            .ToList();

        if (candidates.Count == 0)
            return false;

        var cur = candidates.First();
        var (connected, notConnected) = board.TurnsOf(cur).SplitBy(board.IsConnected);
        var prev = connected.Single();

        var start = board.Checkpoint();
        board.Claim(cur);

        foreach (var candidate in notConnected.OrderBy(x => board.TurnsOf(x).Count))
        {
            if (board.ClosesLoopEarly(prev, cur, candidate))
                continue;

            var mark = board.Checkpoint();
            var others = notConnected.Where(x => x != candidate).ToList();
            others.ForEach(x => board.RemoveTurn(x, cur));
            board.Connect(cur, prev, candidate);

            if (others.Append(candidate).All(x => Verify(board, x)) && SolveInternal(board))
                return true;

            board.Rollback(mark);
        }

        board.Rollback(start);
        return false;
    }

    private static bool Verify(Board board, Point candidate)
    {
        if (board.IsConnected(candidate))
            return true;

        var turns = board.TurnsOf(candidate).ToList();
        var pointers = turns.Where(x => board.PointsTo(x, candidate)).ToList();
        if (turns.Count < 2 || pointers.Count > 2)
            return false;
        if (turns.Count > 2 && pointers.Count < 2)
            return true;

        var (l, r) = pointers.Count == 2 ? (pointers[0], pointers[1]) : (turns[0], turns[1]);
        if (board.ClosesLoopEarly(l, candidate))
            return false;

        board.Connect(candidate, l, r);
        var others = turns.Where(x => x != l && x != r).ToList();
        others.ForEach(x => board.RemoveTurn(x, candidate));

        return others.All(x => Verify(board, x)) && Verify(board, l) && Verify(board, r);
    }

    private sealed class Board
    {
        private readonly Dictionary<Point, (Point conn1, Point conn2)> _graph;
        private readonly Dictionary<Point, HashSet<Point>> _turns;
        private readonly Stack<Action> _undo = new();
        private readonly HashSet<Point> _unprocessed;

        public IReadOnlyDictionary<Point, (Point conn1, Point conn2)> Graph => _graph;

        public IReadOnlySet<Point> Unprocessed => _unprocessed;

        public Board(char[][] array)
        {
            _graph = ParsePipes(array);
            _unprocessed = FindFreeCells(array);
            _turns = BuildTurns();
        }

        public IReadOnlySet<Point> TurnsOf(Point point) => _turns[point];

        public bool IsConnected(Point point) => _graph.ContainsKey(point);

        public int Checkpoint() => _undo.Count;

        public void Rollback(int mark)
        {
            while (_undo.Count > mark)
                _undo.Pop()();
        }

        public void Claim(Point point)
        {
            if (_unprocessed.Remove(point))
                _undo.Push(() => _unprocessed.Add(point));
        }

        public void Connect(Point point, Point conn1, Point conn2)
        {
            _graph[point] = (conn1, conn2);
            _undo.Push(() => _graph.Remove(point));
            Claim(point);
        }

        public void RemoveTurn(Point owner, Point turn)
        {
            if (_turns[owner].Remove(turn))
                _undo.Push(() => _turns[owner].Add(turn));
        }

        public bool PointsTo(Point from, Point to)
            => _graph.TryGetValue(from, out var c) && (c.conn1 == to || c.conn2 == to);

        public bool IsChainEnd(Point point) => _turns[point].Count(_graph.ContainsKey) == 1;

        public bool ClosesLoopEarly(Point from, Point at) => ClosesLoopEarly(from, at, at);

        public bool ClosesLoopEarly(Point from, Point via, Point target)
            => GetChainEnd(from, via) == target && _unprocessed.Count > 1;

        private static HashSet<Point> FindFreeCells(char[][] array)
            => array
                .GetAllPoints()
                .Where(x => array.At(x) == '.')
                .ToHashSet();

        private static Dictionary<Point, (Point conn1, Point conn2)> ParsePipes(char[][] array)
            => array
                .GetAllPoints()
                .Where(point => Pipes.ContainsKey(array.At(point)))
                .ToDictionary(
                    point => point,
                    point =>
                    {
                        var (d1, d2, _) = Pipes[array.At(point)];
                        return (conn1: point + d1, conn2: point + d2);
                    });

        private Dictionary<Point, HashSet<Point>> BuildTurns()
            => _unprocessed.ToDictionary(
                point => point,
                point => point
                    .GetDirectNeighbours()
                    .Where(x => _unprocessed.Contains(x) || PointsTo(x, point))
                    .ToHashSet());

        private Point GetChainEnd(Point cur, Point prev)
        {
            var visited = new HashSet<Point>();
            while (_graph.TryGetValue(cur, out var children) && visited.Add(cur))
            {
                var next = prev == children.conn1 ? children.conn2 : children.conn1;
                prev = cur;
                cur = next;
            }

            return cur;
        }
    }
}
