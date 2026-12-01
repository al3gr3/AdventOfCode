var pairs = File.ReadAllLines("TextFile1.txt")
    .Select(x => int.Parse(x))
    .CountBy(x => x)
    .OrderByDescending(x => x.Value)
    .Select(x => x.Key)
    .ToList();

Console.WriteLine(pairs.Take(3).Product());
Console.WriteLine(pairs.TakeLast(3).Product());