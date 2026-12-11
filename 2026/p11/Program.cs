var lines = File.ReadAllLines("TextFile1.txt");
First();
// [a, b]
var possibles = new[] { (2026L, 2026L) }.ToList();
foreach (var line in lines.Reverse())
{
    var splits = line.Substring(6).Split(' ');
    var nextPossibles = new List<(long,long)>();
    foreach (var acc in possibles)
    {
        if (splits.Contains("if"))
        {
            // the operation was applied conditionally
            var conditionNumber = long.Parse(splits.Last());

            // let's suppose it was not applied, so condition should be false for acc
            // keep only the part of the segment that fails the condition
            nextPossibles.Add(splits.Contains(">")
                ? Clip(acc, long.MinValue, conditionNumber)
                : Clip(acc, conditionNumber, long.MaxValue));

            // now let's suppose it was applied
            var next = DoTheMath(splits, acc);
            // keep only the part of the segment that satisfies the condition
            nextPossibles.Add(splits.Contains(">")
                ? Clip(next, conditionNumber + 1, long.MaxValue)
                : Clip(next, long.MinValue, conditionNumber - 1));
        }
        else
            nextPossibles.Add(DoTheMath(splits, acc));
    }
    possibles = Merge(nextPossibles);
}
Console.WriteLine(possibles.Sum(x => x.Item2 - x.Item1 + 1));

// intersection of [a, b] with [lo, hi]; may be empty (a > b)
static (long, long) Clip((long, long) segment, long lo, long hi) => (Math.Max(segment.Item1, lo), Math.Min(segment.Item2, hi));

// drops empty segments and concatenates overlapping or adjacent ones
static List<(long, long)> Merge(List<(long, long)> segments)
{
    var merged = new List<(long, long)>();
    foreach (var segment in segments.Where(x => x.Item1 <= x.Item2).OrderBy(x => x.Item1))
        if (merged.Count > 0 && segment.Item1 <= merged[^1].Item2 + 1)
            merged[^1] = (merged[^1].Item1, Math.Max(merged[^1].Item2, segment.Item2));
        else
            merged.Add(segment);
    return merged;
}

void First()
{
    var acc = 2026L;
    foreach (var line in lines)
    {
        var splits = line.Substring(6).Split(' ');
        var condition = true;
        if (splits.Contains("if"))
        {
            if (splits.Contains(">"))
                condition = acc > long.Parse(splits.Last());
            else
                condition = acc < long.Parse(splits.Last());
        }
        if (condition)
        {
            if (splits[0] == "acc")
                acc += long.Parse(splits[2]);
            else
                acc = long.Parse(splits[0]) - acc;
        }
    }
    Console.WriteLine(acc);
}

static (long, long) DoTheMath(string[] splits, (long, long) acc) => splits[0] == "acc"
    ? (acc.Item1 - long.Parse(splits[2]), acc.Item2 - long.Parse(splits[2]))
    // negation reverses
    : (long.Parse(splits[0]) - acc.Item2, long.Parse(splits[0]) - acc.Item1);
