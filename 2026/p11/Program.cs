var lines = File.ReadAllLines("TextFile1.txt");
var acc = 2026L;

foreach (var line in lines)
{
    var s = line.Substring(6);
    var splits = s.Split(' ');
    var condition = true;
    if (s.Contains("if"))
    {
        if (s.Contains('>'))
            condition = acc > long.Parse(splits.Last());
        else
            condition = acc < long.Parse(splits.Last());
    }
    if (condition)
    {
        if (s.StartsWith("acc"))
            acc += long.Parse(splits[2]);
        else
            acc = long.Parse(splits[0]) - acc;
    }
}
Console.WriteLine(acc);