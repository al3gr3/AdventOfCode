var lines = File.ReadAllLines("TextFile1.txt");

// "x1,y1 -> x2,y2"
var segments = lines
    .Select(line => line.Split(" -> ")
        .Select(part => part.Split(',').Select(long.Parse).ToArray())
        .Select(xy => new Point(xy[0], xy[1]))
        .ToArray())
    .Select(points => new Segment(points[0], points[1]))
    .ToList();

var s = segments.Where(s => s.IsHorizontal || s.IsVertical).ToArray();

var overlaps = new List<Segment>();

for (var i = 0; i < s.Length; i++)
    for (var j = i + 1; j < s.Length; j++)
        if (s[i].IsVertical && s[j].IsVertical)
        {
            if (s[i].A.X == s[j].A.X)
            {
                var bottom = Math.Max(s[i].Bottom, s[j].Bottom);
                var top = Math.Min(s[i].Top, s[j].Top);
                if (bottom <= top)
                    overlaps.Add(new Segment(new Point(s[i].A.X, bottom), new Point(s[i].A.X, top)));
            }
        }
        else if (s[i].IsHorizontal && s[j].IsHorizontal)
        {
            if (s[i].A.Y == s[j].A.Y)
            {
                var left = Math.Max(s[i].Left, s[j].Left);
                var right = Math.Min(s[i].Right, s[j].Right);
                if (left <= right)
                    overlaps.Add(new Segment(new Point(left, s[i].A.Y), new Point(right, s[i].A.Y)));
            }
        }
        else
        {
            // add a point intersection
            var h = s[i].IsHorizontal ? i : j;
            var v = i + j - h;

            if (s[h].Left <= s[v].A.X && s[v].A.X <= s[h].Right &&
                s[v].Bottom <= s[h].A.Y && s[h].A.Y <= s[v].Top)
            {
                var p = new Point(s[v].A.X, s[h].A.Y);
                overlaps.Add(new Segment(p.Clone(), p.Clone()));
            }
        }

var points = new HashSet<(long, long)>();
foreach (var o in overlaps)
{
    if (o.IsHorizontal)
    {
        for (var x = o.Left; x <= o.Right; x++)
            points.Add((x, o.A.Y));
    }
    else if (o.IsVertical)
    {
        for (var y = o.Bottom; y <= o.Top; y++)
            points.Add((o.A.X, y));
    }
}

Console.WriteLine(points.Count());

var allPoints = new List<Point>();
foreach (var o in segments)
{
    if (o.IsHorizontal)
    {
        for (var x = o.Left; x <= o.Right; x++)
            allPoints.Add(new Point(x, o.A.Y));
    }
    else if (o.IsVertical)
    {
        for (var y = o.Bottom; y <= o.Top; y++)
            allPoints.Add(new Point(o.A.X, y));
    }
    else if (o.IsDiagonal)
    {
        // "/": x and y grow together
        if ((o.A.X < o.B.X) == (o.A.Y < o.B.Y))
            for (var d = 0; d <= o.Right - o.Left; d++)
                allPoints.Add(new Point(o.Left + d, o.Bottom + d));
        // "\": x grows while y shrinks
        else
            for (var d = 0; d <= o.Right - o.Left; d++)
                allPoints.Add(new Point(o.Left + d, o.Top - d));
    }
}

Console.WriteLine(allPoints.GroupBy(x => x.ToString()).Where(grp => grp.Count() > 1).Count());