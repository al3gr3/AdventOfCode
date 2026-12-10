var lines = File.ReadAllLines("TextFile1.txt");
var rules = lines.TakeWhile(s => !string.IsNullOrWhiteSpace(s))
    .Select(x => x.Split(": "))
    .ToDictionary(splits => int.Parse(splits[0]), splits => splits[1]);
var toCheck = lines.Skip(rules.Count + 1).ToList();

var all = Generate(0).ToHashSet();

Console.WriteLine(toCheck.Count(x => all.Contains(x)));

List<string> Generate(int ruleNr)
{
    var s = rules[ruleNr];
    if (s.StartsWith('"'))
        return new[] { s.Replace("\"", "") }.ToList();

    if (s.Contains('|'))
    {
        var splits = s.Split(" | ");
        return Recurse(splits[0]).Concat(Recurse(splits[1])).ToList();
    }
    else
        return Recurse(s);

}

List<string> Recurse(string s)
{
    var splits = s.Split(" ").Select(x => int.Parse(x)).ToArray();
    var result = Generate(splits[0]);
    foreach (var secon in splits.Skip(1))
        result = result.SelectMany(f => Generate(secon).Select(sec => f + sec)).ToList();
    return result;
}