var numbers = File.ReadAllText("TextFile1.txt").Split(' ').Select(int.Parse).ToArray();
var root = new Node();
Recurse(0, root);
Console.WriteLine(root.SumMetadata());
Console.WriteLine(root.Children[0].Value());

int Recurse(int pos, Node parent)
{
    var me = new Node();
    parent.Children.Add(me);
    var amountOfChildren = numbers[pos];
    var amountOfMetas = numbers[pos + 1];
    var nextpos = pos + 2;
    for (var i = 0; i < amountOfChildren; i++)
        nextpos = Recurse(nextpos, me);
    me.Metas = numbers[nextpos..(nextpos + amountOfMetas)];
    return nextpos + amountOfMetas;
}

class Node
{
    public List<Node> Children { get; } = [];
    public int[] Metas { get; set; } = [];

    public int SumMetadata() => Metas.Sum() + Children.Sum(x => x.SumMetadata());

    public int Value() =>
        !Children.Any()
            ? Metas.Sum()
            : Metas.Where(x => 0 <= x - 1 && x - 1 < Children.Count)
                .Sum(x => Children[x - 1].Value());
}
