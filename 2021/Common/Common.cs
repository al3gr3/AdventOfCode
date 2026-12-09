using System.Numerics;

public static class EnumerableExtensions
{
    public static T Product<T>(this IEnumerable<T> source) where T : INumber<T>
        => source.Aggregate(T.One, (a, b) => a * b);
}

public static class DictionaryExtensions
{
    public static TValue? GetOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dict, TKey key)
        => dict.TryGetValue(key, out var value) ? value : default;

    public static TValue GetOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dict, TKey key, TValue defaultValue)
        => dict.TryGetValue(key, out var value) ? value : defaultValue;
}

public class Point
{
    public int X;
    public int Y;

    public static Point[] OrtoDirections => new[]
    {
        new Point { Y = -1, X = 0 },
        new Point { Y = 0, X = 1 },
        new Point { Y = 1, X = 0 },
        new Point { Y = 0, X = -1 },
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

    public Point Add(Point point)
    {
        this.X += point.X;
        this.Y += point.Y;
        return this;
    }

    public bool IsEqual(Point p) => this.X == p.X && this.Y == p.Y;

    public Point AddClone(Point point) => this.Clone().Add(point);

    public Point Clone() => new Point { X = this.X, Y = this.Y };

    public Point Multiply(int i)
    {
        this.X *= i;
        this.Y *= i;
        return this;
    }

    public Point MultiplyClone(int i) => this.Clone().Multiply(i);

    public int Distance(Point u)
    {
        var diff = this.AddClone(u.MultiplyClone(-1));
        return Math.Abs(diff.X) + Math.Abs(diff.Y);
    }
}