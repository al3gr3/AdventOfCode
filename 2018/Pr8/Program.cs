var text = File.ReadAllText("TextFile1.txt").Split(' ').Select(int.Parse).ToArray();
var nodes = new List<Node>();
var root = new Node();
Recurse(0, root);
Console.WriteLine(root.CountMetas());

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

    internal List<Node> Children;
    internal List<int> Metas;
}