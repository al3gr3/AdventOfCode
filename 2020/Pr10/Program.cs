var lines = File.ReadAllLines("TextFile1.txt").Select(int.Parse).Order().ToList();
lines.Insert(0, 0);
lines.Add(lines.Last() + 3);
var diffs = lines.Skip(1).Zip(lines, (a, b) => a - b).CountBy(x => x).ToDictionary();
Console.WriteLine(diffs[3] * diffs[1]);
var dict = lines.ToDictionary(x => x, y => 0L);
dict[0] = 1;
for (var i = 0; i < lines.Count; i++)
    lines.Skip(i + 1).Take(3).Where(x => x - lines[i] < 4).ToList().ForEach(x => dict[x] += dict[lines[i]]);
Console.WriteLine(dict[lines.Last()]);