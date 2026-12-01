using System.Numerics;

public static class EnumerableExtensions
{
    public static T Product<T>(this IEnumerable<T> source) where T : INumber<T>
        => source.Aggregate(T.One, (a, b) => a * b);
}
