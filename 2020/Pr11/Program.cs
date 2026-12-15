var lines = File.ReadAllLines("TextFile1.txt").ToList();

var isChanged = true;
while (isChanged)
{
    var next = new List<string>();
    isChanged = false;
    for (int y = 0; y < lines.Count; y++)
    {
        var row = new string(lines[y].Select((before, x) =>
        {
            if (before == 'L')
            {
                var count = Point.AllDirections
                    .Select(p => p.CloneAdd(new Point(x, y)))
                    .Count(p => IsInBounds(p) && lines[(int)p.Y][(int)p.X] == '#');
                if (count == 0)
                    return '#';
            }
            else if (before == '#')
            {
                var count = Point.AllDirections
                    .Select(p => p.CloneAdd(new Point(x, y)))
                    .Count(p => IsInBounds(p) && lines[(int)p.Y][(int)p.X] == '#');
                if (count >= 4)
                    return 'L';
            }
            return before;
        }).ToArray());

        isChanged |= lines[y] != row;
        next.Add(row);
    }
    lines = next;
}

Console.WriteLine(lines.SelectMany(x => x).Count(c => c == '#'));

bool IsInBounds(Point p) => 0 <= p.X && p.X < lines[0].Length && 0 <= p.Y && p.Y < lines.Count;