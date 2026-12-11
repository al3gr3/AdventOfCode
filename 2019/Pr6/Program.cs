var lines = File.ReadAllLines("TextFile1.txt");

var parent = new Dictionary<string, string>();
var chains = new Dictionary<string, List<string>>();
foreach(var line in lines)
{
    var splits = line.Split(')');
    parent[splits[1]] = splits[0];
}

Console.WriteLine(parent.Keys.Sum(x => FindChain(x).Count));

var youChain = FindChain("YOU");
var sanChain = FindChain("SAN");

var common = youChain.Intersect(sanChain).ToList();

Console.WriteLine(youChain.Count + sanChain.Count - 2 * common.Count);

List<string> FindChain(string s)
{
    if (!parent.TryGetValue(s, out var p))
        return [];
    if (!chains.TryGetValue(s, out var chain))
        chains[s] = chain = [p, .. FindChain(p)];
    return chain;
}