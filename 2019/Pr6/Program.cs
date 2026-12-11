var lines = File.ReadAllLines("TextFile1.txt");

var nodes = new Dictionary<string, List<string>>();
foreach(var line in lines)
{
    var splits = line.Split(')');
    var list = nodes.GetValueOrDefault(splits[0], new List<string>());
    list.Add(splits[1]);
}
var result = 0;
Recurse("COM", 0);
Console.WriteLine(result);

void Recurse(string node, int depth)
{
    result += depth;
    nodes[node].ForEach(x => Recurse(x, depth + 1));
}