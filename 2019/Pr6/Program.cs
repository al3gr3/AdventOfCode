var lines = File.ReadAllLines("TextFile1.txt");

var nodes = new Dictionary<string, List<string>>();
var parent = new Dictionary<string, string>();
foreach(var line in lines)
{
    var splits = line.Split(')');
    if (!nodes.ContainsKey(splits[0]))
        nodes[splits[0]] = new List<string>();
    
    nodes[splits[0]].Add(splits[1]);
    if (!nodes.ContainsKey(splits[1]))
        nodes[splits[1]] = new List<string>();

    parent[splits[1]] = splits[0];
}

var result = 0;
Recurse("COM", 0);
Console.WriteLine(result);

var youChain = FindChain("YOU");
var sanChain = FindChain("SAN");

var common = youChain.Intersect(sanChain).ToList();

Console.WriteLine(youChain.Count + sanChain.Count - 2 * common.Count);
List<string> FindChain(string s)
{
    var result = new List<string>();

    while (parent.ContainsKey(s))
    {
        result.Add(parent[s]);
        s = parent[s];
    }
    return result;
}

void Recurse(string node, int depth)
{
    result += depth;
    nodes[node].ForEach(x => Recurse(x, depth + 1));
}