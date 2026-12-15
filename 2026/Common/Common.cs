using System.Numerics;

public static class EnumerableExtensions
{
    public static T Product<T>(this IEnumerable<T> source) where T : INumber<T>
        => source.Aggregate(T.One, (a, b) => a * b);

    public static string JoinWithSeparator(this IEnumerable<string> source, string sep) => source.Any()
        ? source.Aggregate((s, n) => s + sep + n)
        : "";

    public static string JoinToString(this IEnumerable<char> source) => new string(source.ToArray());
}

public static class DictionaryExtensions
{
    public static TValue? GetOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dict, TKey key)
        => dict.TryGetValue(key, out var value) ? value : default;

    public static TValue GetOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dict, TKey key, TValue defaultValue)
        => dict.TryGetValue(key, out var value) ? value : defaultValue;
}

public class Segment
{
    public Point A;
    public Point B;

    public Segment(Point point1, Point point2)
    {
        this.A = point1;
        this.B = point2;
    }

    public bool IsHorizontal => this.A.Y == this.B.Y;
    public bool IsVertical => this.A.X == this.B.X;
    public bool IsDiagonal => !IsHorizontal && !IsVertical;

    public long Left => Math.Min(A.X, B.X);
    public long Right => Math.Max(A.X, B.X);
    public long Bottom => Math.Min(A.Y, B.Y);
    public long Top => Math.Max(A.Y, B.Y);

    public long Length => IsHorizontal
        ? Right - Left + 1
        : Top - Bottom + 1;
    
    // union of two collinear segments that share at least one cell, otherwise null
    public Segment Union(Segment b)
    {
        var a = this;
        if (a.IsHorizontal && b.IsHorizontal && a.A.Y == b.A.Y && Math.Max(a.Left, b.Left) <= Math.Min(a.Right, b.Right))
            return new Segment(new Point(Math.Min(a.Left, b.Left), a.A.Y), new Point(Math.Max(a.Right, b.Right), a.A.Y));

        if (a.IsVertical && b.IsVertical && a.A.X == b.A.X && Math.Max(a.Bottom, b.Bottom) <= Math.Min(a.Top, b.Top))
            return new Segment(new Point(a.A.X, Math.Min(a.Bottom, b.Bottom)), new Point(a.A.X, Math.Max(a.Top, b.Top)));

        return null;
    }
}

public class Point
{
    public long X;
    public long Y;
    public string Name;
    public string MustBeConnected;
    public int Code;

    public Point() { }
    public Point(long x, long y)
    {
        X = x;
        Y = y;
    }

    public const int Up = 1, Right = 2, Down = 4, Left = 8;

    public static Dictionary<char, int> Glyphs => new Dictionary<char, int>
    {
        { '┐', Left + Down },
        { '┘', Up + Left },
        { '└', Up + Right },
        { '┌', Right + Down },
        { '│', Up + Down },
        { '─', Left + Right },
    };

    public static Point[] OrtoDirections => new[]
    {
        new Point { Y = -1, X = 0,  Code = Up },
        new Point { Y = 0, X = 1,   Code = Right },
        new Point { Y = 1, X = 0,   Code = Down },
        new Point { Y = 0, X = -1,  Code = Left },
    };

    public static Point[] AllDirections => new[]
{
        new Point { Y = 1, X = 0 },
        new Point { Y = 1, X = 1 },
        new Point { Y = 0, X = 1 },
        new Point { Y = -1, X = 1 },
        new Point { Y = -1, X = 0 },
        new Point { Y = -1, X = -1 },
        new Point { Y = 0, X = -1 },
        new Point { Y = 1, X = -1 },
    };

    public Point CloneAdd(Point p) => new(p.X + this.X, p.Y + this.Y);

    public bool IsNextTo(Point point) =>
        this.X == point.X && Math.Abs(this.Y - point.Y) == 1 ||
        this.Y == point.Y && Math.Abs(this.X - point.X) == 1;

    public Point Clone() => CloneAdd(new Point());
    public Point CloneMultyply(int k) => new(k * this.X, k * this.Y);

    public override string ToString() => $"{X},{Y}";

    public long Manhattan(Point point) => Math.Abs(point.X - this.X) + Math.Abs(point.Y - this.Y);

    public bool IsEqual(Point p) => this.X == p.X && this.Y == p.Y;
}