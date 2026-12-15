var lines = File.ReadAllLines("TextFile1.txt").Select(x => x.ToList()).ToList();

var isChanged = true;
while (isChanged)
{
    var next = new List<List<char>>();
    isChanged = false;
    for (int y = 0; y < lines.Count; y++)
    {
        var row = new List<char>();
        for (int x = 0; x < lines[0].Count; x++)
            if (lines[y][x] == 'L')
            {
                var count = Point.AllDirections
                    .Select(p => p.CloneAdd(new Point(x, y)))
                    .Count(p => IsInBounds(p) && lines[(int)p.Y][(int)p.X] == '#');
                if (count == 0)
                {
                    isChanged = true;
                    row.Add('#');
                }
                else
                    row.Add('L');
            }
            else if (lines[y][x] == '#')
            {
                var count = Point.AllDirections
                    .Select(p => p.CloneAdd(new Point(x, y)))
                    .Count(p => IsInBounds(p) && lines[(int)p.Y][(int)p.X] == '#');
                if (count >= 4)
                {
                    isChanged = true;
                    row.Add('L');
                }
                else
                    row.Add('#');
            }
            else
                row.Add(lines[y][x]);

        next.Add(row);
    }
    lines = next;
}

Console.WriteLine(lines.SelectMany(x => x).Count(c => c == '#'));

bool IsInBounds(Point p) => 0 <= p.X && p.X < lines[0].Count && 0 <= p.Y && p.Y < lines.Count;