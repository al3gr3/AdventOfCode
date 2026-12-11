var lines = File.ReadAllLines("TextFile1.txt");
First();

var possibles = new[] { 2026L }.ToList();
foreach (var line in lines.Reverse())
{
    var s = line.Substring(6);
    var splits = s.Split(' ');
    var nextPossibles = new List<long>();
    foreach (var acc in possibles)
    {
        if (s.Contains("if"))
        {
            // the operation was applied conditionally
            
            // let's suppose it was not applied, so condition should be false for acc
            var conditionFailed = s.Contains('>')
                ? !(acc > long.Parse(splits.Last()))
                : !(acc < long.Parse(splits.Last()));
            if (conditionFailed)
                nextPossibles.Add(acc);

            // now let's suppose it was applied
            var next = s.StartsWith("acc")
                ? acc - long.Parse(splits[2])
                : long.Parse(splits[0]) - acc;
            var satisfies = (s.Contains('>'))
                ? next > long.Parse(splits.Last())
                : next < long.Parse(splits.Last());
            
            if (satisfies)
                nextPossibles.Add(next);
        }
        else
        {
            if (s.StartsWith("acc"))
                nextPossibles.Add(acc - long.Parse(splits[2]));
            else
                nextPossibles.Add(long.Parse(splits[0]) - acc);
        }
    }
    possibles = nextPossibles.Distinct().ToList();
}
Console.WriteLine(possibles.Count());

void First()
{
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
}