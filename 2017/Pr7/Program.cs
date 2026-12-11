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
    var weights = parent.Children.Select(x => (x.Name, x.TotalWeight));
    if (weights.Distinct().Count() > 1)
    {
        Console.WriteLine(parent.Name);
    }
    else
        parent.Children.ForEach(Balance);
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