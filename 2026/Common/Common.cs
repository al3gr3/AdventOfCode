using System.Numerics;

public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source) where T : INumber<T>
    {
        public T Product() => source.Aggregate(T.One, (a, b) => a * b);
    }
}
