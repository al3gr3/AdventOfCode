var wave = File.ReadAllLines("TextFile1.txt").ToList();

Console.WriteLine(Solve(CountSimple, 4));
Console.WriteLine(Solve(CountSecond, 5));

bool IsInBounds(Point p) => 0 <= p.X && p.X < wave[0].Length && 0 <= p.Y && p.Y < wave.Count;

int Solve(Func<List<string>, int, int, int> count, int compare)
{
    var lines = wave.ToList();
    var isChanged = true;
    while (isChanged)
    {
        var next = new List<string>();
        isChanged = false;
        for (int y = 0; y < lines.Count; y++)
        {
            var row = lines[y].Select((before, x) =>
            {
                if (before == 'L')
                {
                    if (count(lines, x, y) == 0)
                        return '#';
                }
                else if (before == '#')
                    if (count(lines, x, y) >= compare)
                        return 'L';
                return before;
            }).JoinToString();

            isChanged |= lines[y] != row;
            next.Add(row);
        }
        lines = next;
    }

    return lines.SelectMany(x => x).Count(c => c == '#');
}

int CountSimple(List<string> lines, int x, int y) => Point.AllDirections
    .Select(p => p.CloneAdd(new Point(x, y)))
    .Count(p => IsInBounds(p) && lines[(int)p.Y][(int)p.X] == '#');

int CountSecond(List<string> lines, int x, int y) => Point.AllDirections
    .Select(dir => Enumerable.Range(1, 100).Select(k => new Point(x, y).CloneAdd(new Point(dir.X * k, dir.Y * k)))
    .TakeWhile(p => IsInBounds(p)).FirstOrDefault(p => "#L".Contains(lines[(int)p.Y][(int)p.X])))
    .Count(p => p != null && lines[(int)p.Y][(int)p.X] == '#');
