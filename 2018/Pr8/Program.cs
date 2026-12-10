var text = File.ReadAllText("TextFile1.txt").Split(' ').Select(int.Parse).ToArray();
var nodes = new List<Node>();
var root = new Node();
Recurse(0, root);
Console.WriteLine(root.CountMetas());
Console.WriteLine(root.Children[0].Solve2());

int Recurse(int pos, Node parent)
{
    var me = new Node();
    parent.Children.Add(me);
    var amountOfChildren = text[pos];
    var amountOfMetas = text[pos + 1];
    var nextpos = pos + 2;
    for (var i = 0; i < amountOfChildren; i++)
    {
        nextpos = Recurse(nextpos, me);
    }
    me.Metas = text.Skip(nextpos).Take(amountOfMetas).ToList();
    return nextpos + amountOfMetas;
}

internal class Node
{
    internal Node()
    {
        Children = [];
        Metas = [];
    }

    internal int CountMetas() => this.Metas.Sum() + this.Children.Sum(x => x.CountMetas());

    internal int Solve2()
    {
        if (!Children.Any())
            return this.Metas.Sum();
        return this.Metas.Where(x => 0 <= x - 1 && x - 1 < this.Children.Count)
            .Sum(x => this.Children[x - 1].Solve2());
    }

    internal List<Node> Children;
    internal List<int> Metas;
}