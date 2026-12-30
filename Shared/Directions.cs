namespace Shared;

public readonly record struct Direction(int Dx, int Dy)
{
    public static readonly Direction North = new(-1, 0);
    public static readonly Direction South = new(1, 0);
    public static readonly Direction West = new(0, -1);
    public static readonly Direction East = new(0, 1);

    public static Direction[] AllDirect => [South, North, East, West];

    public static implicit operator Direction((int dx, int dy) d) => new(d.dx, d.dy);
    public static implicit operator Direction(Point p) => new(p.X, p.Y);
    public static implicit operator (int dx, int dy)(Direction d) => (d.Dx, d.Dy);
}