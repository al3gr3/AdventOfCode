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
    public string Name;
    public string MustBeConnected;
    public int Code;

    public bool IsNextTo(Point point) =>
        this.X == point.X && Math.Abs(this.Y - point.Y) == 1 ||
        this.Y == point.Y && Math.Abs(this.X - point.X) == 1;
}