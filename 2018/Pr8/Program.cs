var numbers = File.ReadAllText("TextFile1.txt").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse).ToArray();
var position = 0;
var root = Node.Parse(numbers, ref position);
Console.WriteLine(root.SumMetadata());
Console.WriteLine(root.Value());

internal class Node
{
    public required List<Node> Children { get; init; }
    public required int[] Metadata { get; init; }

    public static Node Parse(int[] numbers, ref int position)
    {
        var childCount = numbers[position++];
        var metadataCount = numbers[position++];
        var children = new List<Node>();
        for (var i = 0; i < childCount; i++)
            children.Add(Parse(numbers, ref position));
        var metadata = numbers[position..(position + metadataCount)];
        position += metadataCount;
        return new Node { Children = children, Metadata = metadata };
    }

    public int SumMetadata() => Metadata.Sum() + Children.Sum(child => child.SumMetadata());

    public int Value() => Children.Count == 0
        ? Metadata.Sum()
        : Metadata.Where(m => m >= 1 && m <= Children.Count).Sum(m => Children[m - 1].Value());
}
