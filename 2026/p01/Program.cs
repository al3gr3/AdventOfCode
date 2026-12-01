var pairs = File.ReadAllLines("TextFile1.txt")
    .Select(x => int.Parse(x))
    .CountBy(x => x)
    .OrderByDescending(x => x.Value);
Console.WriteLine(pairs.Take(3).Aggregate(1, (s, n) => s * n.Key));
Console.WriteLine(pairs.Reverse().Take(3).Aggregate(1, (s, n) => s * n.Key));