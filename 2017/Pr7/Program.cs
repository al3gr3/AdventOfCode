var lines = File.ReadAllLines("TextFile1.txt");
var nodes = lines.Select(x => Node.Parse(x)).ToDictionary(x => x.Name);

var allChildren = nodes.SelectMany(x => x.Value.Children);
var allNames = nodes.Keys;
var root = allNames.Except(allChildren).First();
Console.WriteLine(root);
Balance(nodes[root]);

void Balance(Node parent)
{
    var weights = parent.Children.Select(x => (Name: x, nodes[x].TotalWeight(nodes)));
    if (weights.Distinct().Count() > 1)
    {
        Console.WriteLine(parent.Name);
    }
    else
        parent.Children.ForEach(x => Balance(nodes[x]));

}

internal class Node
{
    internal int Weight;
    internal string Name;
    internal List<string> Children;

    internal static Node Parse(string line)
    {
        var splits = line.Split(new[] { " ", "(", ")", "->", "," }, StringSplitOptions.RemoveEmptyEntries);
        return new Node
        {

            Name = splits[0],
            Weight = int.Parse(splits[1]),
            Children = splits.Skip(2).ToList()
        };
    }

    internal int? totalWeight;
    internal int TotalWeight(Dictionary<string, Node> nodes)
    {
        if (!totalWeight.HasValue)
            totalWeight = (Weight + Children.Sum(x => nodes[x].TotalWeight(nodes)));
        return totalWeight.Value;
    }
}