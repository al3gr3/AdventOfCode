var lines = File.ReadAllLines("TextFile1.txt");

var parent = new Dictionary<string, string>();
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
    var result = new List<string>();

    while (parent.ContainsKey(s))
    {
        result.Add(parent[s]);
        s = parent[s];
    }
    return result;
}