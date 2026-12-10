var lines = File.ReadAllLines("TextFile1.txt");
var rules = lines.TakeWhile(s => !string.IsNullOrWhiteSpace(s))
    .Select(x => x.Split(": "))
    .ToDictionary(splits => splits[0], splits => splits[1]);
var toCheck = lines.Skip(rules.Count + 1).ToList();

var maxLength = toCheck.Max(x => x.Length);

var all = Generate("0", 0).ToHashSet();
Console.WriteLine(toCheck.Count(x => all.Contains(x)));

rules["8"] = "42 | 42 8";
rules["11"] = "42 31 | 42 11 31";

var all2 = Generate("0", 0).ToHashSet();
Console.WriteLine(toCheck.Count(x => all2.Contains(x)));

List<string> Generate(string ruleNr, int depth)
{
    if (depth > maxLength)
        return new[] { "" }.ToList();
    var s = rules[ruleNr];
    if (s.StartsWith('"'))
        return new[] { s.Replace("\"", "") }.ToList();

    return s.Split(" | ")
        .Select(x => Recurse(x, depth))
        .Aggregate((s, n) => s.Concat(n).ToList());
}

List<string> Recurse(string s, int depth) =>
    s.Split(" ")
    .Select(x => Generate(x, depth + 1))
    .Aggregate((result, secon) => result.SelectMany(f => secon.Select(sec => f + sec)).ToList());
