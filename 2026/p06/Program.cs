var lines = File.ReadAllLines("TextFile1.txt");
var dict = new Dictionary<int, List<int>>();
foreach (var line in lines)
{
    var splits = line.Split(['-', ','], StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
    foreach (var b in splits[1..])
    {
        Link(splits[0], b);
        Link(b, splits[0]);
    }
}

void Link(int a, int b) => (dict.TryGetValue(a, out var l) ? l : dict[a] = []).Add(b);

var corners = dict.Where(x => x.Value.Count == 2).ToList();
var shortestPaths = corners.Select(x => FindShortestPath(x.Key)).ToArray();

var middle = Enumerable.Range(1, dict.Count).First(x => shortestPaths.All(d => d[x] == shortestPaths[0][x]));
var dim = shortestPaths[0].Values.Max() / 2;

Console.WriteLine(middle);

corners.ForEach(x => Console.WriteLine($"{x.Key} - {shortestPaths[0][x.Key]}"));

new[] { 1, 2, 3, 2026 }.ToList().ForEach(x =>
{
    Console.WriteLine($"{x} - {(shortestPaths[0][x] + shortestPaths[1][x] - dim) / 2}");
    Console.WriteLine($"{x} - {(shortestPaths[2][x] + shortestPaths[1][x] - dim) / 2}");
});

Dictionary<int, int> FindShortestPath(int start)
{
    var distance = new Dictionary<int, int>() { { start, 0 } };
    var wave = new List<int> { start };
    while (wave.Any())
        wave = wave.SelectMany(a => dict[a].Where(b => distance.TryAdd(b, distance[a] + 1))).ToList();
    return distance;
}
