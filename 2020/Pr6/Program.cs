var text = File.ReadAllText("TextFile1.txt").Replace("\r\n", "\n");
// groups are separated by a blank line; each line in a group is one person's answers
var groups = text
    .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(block => block.Split('\n'))
    .ToList();
Console.WriteLine(groups.Sum(grp => grp.SelectMany(x => x).Distinct().Count()));
Console.WriteLine(groups.Sum(grp => grp.Select(x => x.ToCharArray()).Aggregate((s, n) => s.Intersect(n).ToArray()).Count()));