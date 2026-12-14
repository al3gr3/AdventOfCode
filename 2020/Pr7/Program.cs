var lines = File.ReadAllLines("TextFile1.txt");

var dict = new Dictionary<string, List<(int Count, string Color)>>();
foreach (var line in lines)
{
    var splits = line
        .Replace(".", "")
        .Replace("no other bags", "")
        .Split(" contain ", StringSplitOptions.RemoveEmptyEntries);
    var index = splits[0].Replace(" bags", "");
    dict[index] = splits.Length == 1
        ? new()
        : splits[1].Split(", ").Select(x =>
        {
            var parts = x.Split(' ');
            return (int.Parse(parts[0]), $"{parts[1]} {parts[2]}");
        }).ToList();
}
First();
Console.WriteLine(Second("shiny gold"));

void First()
{
    // inner color -> colors of the bags that directly contain it
    var containedIn = dict
        .SelectMany(kvp => kvp.Value.Select(x => (Inner: x.Color, Outer: kvp.Key)))
        .ToLookup(x => x.Inner, x => x.Outer);

    var queue = new Queue<string>();
    var visited = new HashSet<string>();
    queue.Enqueue("shiny gold");
    visited.Add("shiny gold");
    while (queue.Count > 0)
        foreach (var outer in containedIn[queue.Dequeue()])
            if (visited.Add(outer))
                queue.Enqueue(outer);

    Console.WriteLine(visited.Count - 1);
}

int Second(string parent) =>
    dict[parent].Sum(x => x.Count + x.Count * Second(x.Color));
