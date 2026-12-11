var lines = File.ReadAllLines("TextFile1.txt");
First();
// [a, b)
var possibles = new[] { (2026L, 2027L) }.ToList();
foreach (var line in lines.Reverse())
{
    var s = line.Substring(6);
    var splits = s.Split(' ');
    var nextPossibles = new List<(long,long)>();
    foreach (var acc in possibles)
    {
        if (s.Contains("if"))
        {
            // the operation was applied conditionally
            var conditionNumber = long.Parse(splits.Last());
            // let's suppose it was not applied, so condition should be false for acc
            var conditionFailed = s.Contains('>')
                ? !(acc.Item1 > conditionNumber)
                : !(acc.Item2 < conditionNumber);
            if (conditionFailed)
                // todo: we can only add the segment that satisfies, maybe need split
                nextPossibles.Add(acc);

            // now let's suppose it was applied
            var next = s.StartsWith("acc")
                ? (acc.Item1 - long.Parse(splits[2]), acc.Item2 - long.Parse(splits[2]))
                // negation reverses
                : (long.Parse(splits[0]) - acc.Item2, long.Parse(splits[0]) - acc.Item1);
            
            // todo: we can only add the segment that satisfies, maybe need split
            var satisfies = (s.Contains('>'))
                ? next > conditionNumber
                : next < conditionNumber;

            if (satisfies)
                nextPossibles.Add(next);
        }
        else
        {
            if (s.StartsWith("acc"))
                nextPossibles.Add((acc.Item1 - long.Parse(splits[2]), acc.Item2 - long.Parse(splits[2])));
            else
                // negation reverses
                nextPossibles.Add((long.Parse(splits[0]) - acc.Item2, long.Parse(splits[0]) - acc.Item1));
        }
    }
    // todo: concat those that are adjust
    possibles = nextPossibles.Where(x => x.Item1 != x.Item2).Distinct().ToList();
}
Console.WriteLine(possibles.Sum(x => x.Item2 - x.Item1));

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