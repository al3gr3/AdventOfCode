var lines = File.ReadAllLines("TextFile1.txt");
var nodes = lines.Select(x => Node.Parse(x)).ToDictionary(x => x.Name);
foreach (var node in nodes.Values)
    node.Children = node.ChildNames.Select(x => nodes[x]).ToList();

var allChildren = nodes.Values.SelectMany(x => x.Children);
var root = nodes.Values.Except(allChildren).First();
Console.WriteLine(root.Name);
Balance(root);

void Balance(Node parent)
{
    var groups = parent.Children.GroupBy(x => x.TotalWeight).ToList();
    if (groups.Count() == 2)
    {
        var orderedGroups = groups.OrderBy(x => x.Count()).ToList();
        var exceptionalDisk = orderedGroups[0].First();
        
        Console.WriteLine($"{parent.Name}->{exceptionalDisk.Name}, {exceptionalDisk.TotalWeight}, {exceptionalDisk.Weight}, {orderedGroups[1].Key}");
        Console.WriteLine(exceptionalDisk.Weight - (exceptionalDisk.TotalWeight - orderedGroups[1].Key));

        Balance(exceptionalDisk);
    }
}

internal class Node
{
    internal int Weight;
    internal string Name;
    internal List<string> ChildNames;
    internal List<Node> Children = [];

    internal static Node Parse(string line)
    {
        var splits = line.Split(new[] { " ", "(", ")", "->", "," }, StringSplitOptions.RemoveEmptyEntries);
        return new Node
        {
            Name = splits[0],
            Weight = int.Parse(splits[1]),
            ChildNames = splits.Skip(2).ToList()
        };
    }

    int? totalWeight;
    internal int TotalWeight => totalWeight ??= Weight + Children.Sum(x => x.TotalWeight);
}