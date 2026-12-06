var lines = File.ReadAllLines("TextFile1.txt");
var dict = new Dictionary<int, List<int>>();
foreach (var line in lines)
{
    var splits = line.Split(['-', ','], StringSplitOptions.RemoveEmptyEntries).Select(x => int.Parse(x)).ToArray();

    var first = splits.FirstOrDefault();
    if (dict.ContainsKey(first))
        dict[first].AddRange(splits.Skip(1));
    else
        dict[first] = splits.Skip(1).ToList();

    foreach (var second in splits.Skip(1))
    {
        if (dict.ContainsKey(second))
            dict[second].Add(first);
        else
            dict[second] = new[]{ first }.ToList();
    }
}

var corners = dict.Where(x => x.Value.Count == 2).ToList();
var wave = corners;
var shortestPaths = corners.Select(x => FindShortestPath(x.Key)).ToArray();

var middle = Enumerable.Range(1, dict.Count).First(x => shortestPaths.All(dict => dict[x] == shortestPaths[0][x]));
var dim = shortestPaths[0].Values.Max() / 2;

Console.WriteLine(middle);

new[] { 1, 2, 3, 2026 }.ToList().ForEach(x =>
{
    Console.WriteLine($"{x} - {(shortestPaths[0][x] + shortestPaths[1][x] - dim) / 2}");
    Console.WriteLine($"{x} - {(shortestPaths[2][x] + shortestPaths[1][x] - dim) / 2}");
});

Dictionary<int, int> FindShortestPath(int start)
{
    var distance = new Dictionary<int, int>();
    distance[start] = 0;
    var wave = new List<int>
    {
        start
    };
    while (wave.Count > 0)
    {
        var nextWave = new List<int>();
        foreach (var first in wave)
        {
            foreach (var second in dict[first])
            {
                if (!distance.ContainsKey(second))
                {
                    distance[second] = distance[first] + 1;
                    nextWave.Add(second);
                }
            }
        }
        wave = nextWave;
    }
    return distance;
}


