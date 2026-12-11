var lines = File.ReadAllLines("TextFile1.txt");
var nodes = lines.Select(x => Node.Parse(x));

var allChildren = nodes.SelectMany(x => x.Children);
var allNames = nodes.Select(x => x.Name);
Console.WriteLine(allNames.Except(allChildren).First());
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
}
//fwft (72) -> ktlj, cntj, xhth
//qoyq (66)
