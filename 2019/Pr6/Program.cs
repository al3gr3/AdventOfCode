var lines = File.ReadAllLines("TextFile1.txt");

var nodes = new Dictionary<string, List<string>>();
foreach(var line in lines)
{
    var splits = line.Split(')');
    if (!nodes.ContainsKey(splits[0]))
        nodes[splits[0]] = new List<string>();
    
    nodes[splits[0]].Add(splits[1]);
    if (!nodes.ContainsKey(splits[1]))
        nodes[splits[1]] = new List<string>();
}
var result = 0;
Recurse("COM", 0);
Console.WriteLine(result);

void Recurse(string node, int depth)
{
    result += depth;
    nodes[node].ForEach(x => Recurse(x, depth + 1));
}